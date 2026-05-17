using Microsoft.AspNetCore.Mvc;
using ComputerApi.DTOs;
using ComputerApi.Services;

namespace ComputerApi.Controllers;

[ApiController]
[Route("api/pcs")]
public class PCsController : ControllerBase
{
    private readonly IPCService _service;

    public PCsController(IPCService service)
    {
        _service = service;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PCListDto>>> GetAll()
    {
        var pcs = await _service.GetAllAsync();
        return Ok(pcs);
    }
    
    [HttpGet("{id}/components")]
    public async Task<ActionResult<PCDetailDto>> GetByIdWithComponents(int id)
    {
        var pc = await _service.GetByIdWithComponentsAsync(id);
        if (pc is null)
            return NotFound($"PC with id {id} not found.");

        return Ok(pc);
    }
    
    [HttpPost]
    public async Task<ActionResult<PCListDto>> Create([FromBody] PCRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetByIdWithComponents), new { id = created.Id }, created);
    }
    
    [HttpPut("{id}")]
    public async Task<ActionResult<PCListDto>> Update(int id, [FromBody] PCRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = await _service.UpdateAsync(id, dto);
        if (updated is null)
            return NotFound($"PC with id {id} not found.");

        return Ok(updated);
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
            return NotFound($"PC with id {id} not found.");

        return NoContent();
    }
}
