using Microsoft.AspNetCore.Mvc;
using PHC.Server.Models;
using PHC.Server.Services;

namespace PHC.Server.Controllers;

[ApiController]
[Route("api/graph/write")]
public sealed class GraphWriteController : ControllerBase
{
    private readonly IGraphWriteService _write;

    public GraphWriteController(IGraphWriteService write) => _write = write;

    /// POST /api/graph/write/person
    [HttpPost("person")]
    public async Task<IActionResult> UpsertPerson([FromBody] UpsertPersonRequest req, CancellationToken ct)
    {
        await _write.UpsertPersonAsync(req, ct);
        return CreatedAtRoute(
            routeName: "GetMind", // GraphController의 GetMind에 [Name="GetMind"] 붙여두면 좋음
            routeValues: new { slug = req.Slug },
            value: new { ok = true, slug = req.Slug }
        );
    }

    /// POST /api/graph/write/org
    [HttpPost("org")]
    public async Task<IActionResult> UpsertOrg([FromBody] UpsertOrgRequest req, CancellationToken ct)
    {
        await _write.UpsertOrgAsync(req, ct);
        return Ok(new { ok = true, slug = req.Slug });
    }

    /// POST /api/graph/write/connect
    [HttpPost("connect")]
    public async Task<IActionResult> Connect([FromBody] ConnectRequest req, CancellationToken ct)
    {
        await _write.ConnectAsync(req, ct);
        return Ok(new { ok = true, from = req.FromSlug, to = req.ToSlug, type = req.RelType });
    }

    /// POST /api/graph/write/bulk
    [HttpPost("bulk")]
    public async Task<IActionResult> Bulk([FromBody] BulkUpsertRequest req, CancellationToken ct)
    {
        await _write.BulkUpsertAsync(req, ct);
        return Ok(new { ok = true });
    }
}