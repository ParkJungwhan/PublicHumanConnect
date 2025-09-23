using Microsoft.AspNetCore.Mvc;
using PHC.Server.Models;
using PHC.Server.Services;

namespace PHC.Server.Controllers;

[ApiController]
[Route("api/graph/person")]
public class GraphController : Controller
{
    private readonly IGraphService _graph;

    public GraphController(IGraphService graph) => _graph = graph;

    /// <summary>
    /// 중심 노드만(Children 없이) 반환 → 프론트에서 최초 생성용
    /// GET /api/graph/person/{slug}/center
    /// </summary>
    [HttpGet("{slug}/center")]
    [ProducesResponseType(typeof(MindMapData), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCenter([FromRoute] string slug, CancellationToken ct)
    {
        var node = await _graph.GetPersonAsCenterAsync(slug, ct);
        return Ok(new MindMapData { NodeData = node });
    }

    /// <summary>
    /// 1-홉 이웃까지 포함한 MindMap 반환
    /// GET /api/graph/person/{slug}?limit=60
    /// </summary>
    [HttpGet("{slug}")]
    [ProducesResponseType(typeof(MindMapData), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMind([FromRoute] string slug, [FromQuery] int? limit, CancellationToken ct)
    {
        var node = await _graph.GetPersonNeighborsAsMindAsync(slug, limit.GetValueOrDefault(60), ct);
        return Ok(new MindMapData { NodeData = node, Layout = "logicalStructure", Theme = "default" });
    }

    /// <summary>
    /// 확장용: children만 반환 (merge 용도)
    /// GET /api/graph/person/{slug}/neighbors?limit=50
    /// </summary>
    [HttpGet("{slug}/neighbors")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNeighbors([FromRoute] string slug, [FromQuery] int? limit, CancellationToken ct)
    {
        var node = await _graph.GetPersonNeighborsAsMindAsync(slug, limit.GetValueOrDefault(50), ct);
        return Ok(new
        {
            slug = node.Slug,
            center = node.Text,
            children = node.Children ?? new List<MindNode>()
        });
    }
}