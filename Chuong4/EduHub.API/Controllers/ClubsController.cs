using EduHub.API.Contracts;
using EduHub.Application.Clubs;
using EduHub.Application.Common;
using EduHub.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClubsController(ClubService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ClubDto>>> Search(
        [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
        => Ok(await service.SearchAsync(new SearchClubsQuery(search, page, pageSize), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClubDto>> GetById(Guid id, CancellationToken ct)
        => Ok(await service.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<ClubDto>> Create(SaveClubRequest req, CancellationToken ct)
    {
        var dto = await service.CreateAsync(new SaveClubCommand(req.Name, req.Description), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ClubDto>> Update(Guid id, SaveClubRequest req, CancellationToken ct)
        => Ok(await service.UpdateAsync(id, new SaveClubCommand(req.Name, req.Description), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}
