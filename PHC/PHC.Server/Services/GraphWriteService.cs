// Services/GraphWriteService.cs
using Neo4j.Driver;
using PHC.Server.Models;

namespace PHC.Server.Services;

public interface IGraphWriteService
{
    Task UpsertPersonAsync(UpsertPersonRequest req, CancellationToken ct = default);

    Task UpsertOrgAsync(UpsertOrgRequest req, CancellationToken ct = default);

    Task ConnectAsync(ConnectRequest req, CancellationToken ct = default);

    Task BulkUpsertAsync(BulkUpsertRequest req, CancellationToken ct = default);
}

public sealed class GraphWriteService : IGraphWriteService
{
    private readonly IDriver _driver;

    public GraphWriteService(IDriver driver) => _driver = driver;

    public async Task UpsertPersonAsync(UpsertPersonRequest req, CancellationToken ct = default)
    {
        await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Write));
        await session.ExecuteWriteAsync(async tx =>
        {
            await tx.RunAsync("""
                MERGE (p:Person {slug: $slug})
                SET p.name_ko = $nameKo,
                    p.name_en = $nameEn,
                    p.aka     = coalesce($aka, []),
                    p.party   = $party,
                    p.birth   = $birth
                SET p += coalesce($extra, {})
                RETURN p
            """, new
            {
                slug = req.Slug,
                nameKo = req.NameKo,
                nameEn = req.NameEn,
                aka = req.Aka,
                party = req.Party,
                birth = req.Birth,
                extra = req.Extra
            });
        });
    }

    public async Task UpsertOrgAsync(UpsertOrgRequest req, CancellationToken ct = default)
    {
        await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Write));
        await session.ExecuteWriteAsync(async tx =>
        {
            await tx.RunAsync("""
                MERGE (o:Org {slug: $slug})
                SET o.name_ko = $nameKo,
                    o.type    = $type
                SET o += coalesce($extra, {})
                RETURN o
            """, new
            {
                slug = req.Slug,
                nameKo = req.NameKo,
                type = req.Type,
                extra = req.Extra
            });
        });
    }

    public async Task ConnectAsync(ConnectRequest req, CancellationToken ct = default)
    {
        // 라벨 화이트리스트
        var fromLabel = (req.FromLabel == "Org") ? "Org" : "Person";
        var toLabel = (req.ToLabel == "Org") ? "Org" : "Person";
        var relType = string.IsNullOrWhiteSpace(req.RelType) ? "CONNECTED" : req.RelType.Trim();

        await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Write));
        await session.ExecuteWriteAsync(async tx =>
        {
            var cypher = $@"
                MATCH (a:{fromLabel} {{slug: $fromSlug}})
                MATCH (b:{toLabel}   {{slug: $toSlug}})
                MERGE (a)-[r:{relType}]->(b)
                SET r.weight = $weight,
                    r.since  = $since,
                    r.until  = $until,
                    r.role   = $role,
                    r.source = $source
                RETURN r
            ";
            await tx.RunAsync(cypher, new
            {
                fromSlug = req.FromSlug,
                toSlug = req.ToSlug,
                weight = req.Weight,
                since = req.Since,
                until = req.Until,
                role = req.Role,
                source = req.Source
            });
        });
    }

    public async Task BulkUpsertAsync(BulkUpsertRequest req, CancellationToken ct = default)
    {
        await using var session = _driver.AsyncSession(o => o.WithDefaultAccessMode(AccessMode.Write));
        await session.ExecuteWriteAsync(async tx =>
        {
            if (req.People != null)
            {
                foreach (var p in req.People)
                {
                    await tx.RunAsync("""
                        MERGE (n:Person {slug: $slug})
                        SET n.name_ko = $nameKo,
                            n.name_en = $nameEn,
                            n.aka     = coalesce($aka, []),
                            n.party   = $party,
                            n.birth   = $birth
                        SET n += coalesce($extra, {})
                        RETURN n
                    """, new
                    {
                        slug = p.Slug,
                        nameKo = p.NameKo,
                        nameEn = p.NameEn,
                        aka = p.Aka,
                        party = p.Party,
                        birth = p.Birth,
                        extra = p.Extra
                    });
                }
            }

            if (req.Orgs != null)
            {
                foreach (var o in req.Orgs)
                {
                    await tx.RunAsync("""
                        MERGE (n:Org {slug: $slug})
                        SET n.name_ko = $nameKo,
                            n.type    = $type
                        SET n += coalesce($extra, {})
                        RETURN n
                    """, new { slug = o.Slug, nameKo = o.NameKo, type = o.Type, extra = o.Extra });
                }
            }

            if (req.Relations != null)
            {
                foreach (var r in req.Relations)
                {
                    var fromLabel = (r.FromLabel == "Org") ? "Org" : "Person";
                    var toLabel = (r.ToLabel == "Org") ? "Org" : "Person";
                    var relType = string.IsNullOrWhiteSpace(r.RelType) ? "CONNECTED" : r.RelType.Trim();
                    var cypher = $@"
                        MATCH (a:{fromLabel} {{slug: $fromSlug}})
                        MATCH (b:{toLabel}   {{slug: $toSlug}})
                        MERGE (a)-[x:{relType}]->(b)
                        SET x.weight = $weight,
                            x.since  = $since,
                            x.until  = $until,
                            x.role   = $role,
                            x.source = $source
                        RETURN x
                    ";
                    await tx.RunAsync(cypher, new
                    {
                        fromSlug = r.FromSlug,
                        toSlug = r.ToSlug,
                        weight = r.Weight,
                        since = r.Since,
                        until = r.Until,
                        role = r.Role,
                        source = r.Source
                    });
                }
            }
        });
    }
}