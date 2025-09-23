// Services/GraphService.cs
using System.Data.Entity;
using Neo4j.Driver;
using PHC.Server.Models;

namespace PHC.Server.Services;

public interface IGraphService
{
    Task<MindNode> GetPersonNeighborsAsMindAsync(string slug, int limit = 50, CancellationToken ct = default);

    Task<MindNode> GetPersonAsCenterAsync(string slug, CancellationToken ct = default);
}

public sealed class GraphService : IGraphService, IAsyncDisposable
{
    private readonly IDriver _driver;

    public GraphService(IDriver driver) => _driver = driver;

    // Center node only (children 없이 Center만)
    public async Task<MindNode> GetPersonAsCenterAsync(string slug, CancellationToken ct = default)
    {
        await using var session = _driver.AsyncSession();
        var cursor = await session.RunAsync("""
            MATCH (p:Person {slug: $slug})
            RETURN p LIMIT 1
        """, new { slug });

        //var rec = await cursor.SingleOrDefaultAsync(ct);
        var rec = await cursor.ToListAsync(ct).ContinueWith(t => t.Result.SingleOrDefault(), ct);
        if (rec is null) throw new KeyNotFoundException($"person:{slug} not found");

        var p = rec["p"].As<INode>();
        var centerName = p.Properties.TryGetValue("name_ko", out var n) ? n.As<string>() : (string?)p.Properties.GetValueOrDefault("name") ?? slug;

        return new MindNode
        {
            Text = centerName ?? slug,
            Slug = p.Properties.TryGetValue("slug", out var s) ? s.As<string>() : slug,
            Children = new()
        };
    }

    // 1-홉 이웃을 children 으로 변환 (simple-mind-map 호환)
    public async Task<MindNode> GetPersonNeighborsAsMindAsync(string slug, int limit = 50, CancellationToken ct = default)
    {
        await using var session = _driver.AsyncSession();
        var cursor = await session.RunAsync("""
            MATCH (p:Person {slug: $slug})-[r:CONNECTED|ALLY_OF|RIVAL_OF|AFFILIATED_WITH]-(n)
            RETURN p, n, r
            ORDER BY coalesce(r.weight, 0.0) DESC, labels(n)[0] ASC, n.slug ASC
            LIMIT $limit
        """, new { slug, limit });

        string centerName = slug;
        string centerSlug = slug;
        var children = new List<MindNode>();

        await cursor.ForEachAsync(rec =>
        {
            var p = rec["p"].As<INode>();
            var n = rec["n"].As<INode>();
            var r = rec["r"].As<IRelationship>();

            if (p.Properties.TryGetValue("name_ko", out var cn)) centerName = cn.As<string>();
            if (p.Properties.TryGetValue("slug", out var cs)) centerSlug = cs.As<string>();

            var nName = n.Properties.TryGetValue("name_ko", out var nn)
                ? nn.As<string>()
                : (n.Properties.TryGetValue("name", out var n1) ? n1.As<string>() : n.ElementId);

            var nSlug = n.Properties.TryGetValue("slug", out var ns) ? ns.As<string>() : null;

            var edge = new Dictionary<string, object?>
            {
                ["type"] = r.Type,
                ["weight"] = r.Properties.TryGetValue("weight", out var w) ? w : null,
                ["since"] = r.Properties.TryGetValue("since", out var s) ? s : null,
                ["role"] = r.Properties.TryGetValue("role", out var role) ? role : null,
                ["source"] = r.Properties.TryGetValue("source", out var src) ? src : null
            };

            children.Add(new MindNode
            {
                Text = nName,
                Slug = nSlug,
                Edge = edge
            });
        });
        //}, ct);

        return new MindNode
        {
            Text = centerName,
            Slug = centerSlug,
            Children = children
        };
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}