using Microsoft.AspNetCore.Mvc;
using APBD5.DTOs;
using APBD5.Services;

namespace APBD5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService) { _pcService = pcService; }

    [HttpGet]
    public async Task<IActionResult> GetAllPcs()
    {
        return Ok(await _pcService.GetAllPcsAsync());
    }

    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetPcComponents(int id)
    {
        var pcWithComponents = await _pcService.GetPcWithComponentsAsync(id);
        if (pcWithComponents == null) return NotFound();
        return Ok(pcWithComponents);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePc([FromBody] PcRequestDto dto)
    {
        var created = await _pcService.CreatePcAsync(dto);
        return CreatedAtAction(nameof(GetPcComponents), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePc(int id, [FromBody] PcRequestDto dto)
    {
        var updated = await _pcService.UpdatePcAsync(id, dto);
        if (!updated) return NotFound();
        return Ok(dto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePc(int id)
    {
        var deleted = await _pcService.DeletePcAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}