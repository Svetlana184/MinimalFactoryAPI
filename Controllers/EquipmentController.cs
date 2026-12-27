using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FactoryAPI.Controllers;

[ApiController]
[Route("api/equipment")]
public class EquipmentController : ControllerBase
{
    private readonly PostgresContext _db;
    public EquipmentController(PostgresContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = await _db.Equipments.ToListAsync();
        return Ok(query);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var eq = await _db.Equipments.FindAsync(id);
        return eq is null ? NotFound() : Ok(eq);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Equipment eq)
    {
        _db.Equipments.Add(eq);
        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] Equipment eq)
    {
        var old_eq = await _db.Equipments.FindAsync(id);
        if (old_eq is null) return NotFound();

        _db.Entry(old_eq).CurrentValues.SetValues(eq);
        old_eq.EquipmentNumber = id;
        await _db.SaveChangesAsync();
        return Ok(eq);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var old_eq = await _db.Equipments.FindAsync(id);
        if (old_eq is null) return NotFound();

        _db.Equipments.Remove(old_eq);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}