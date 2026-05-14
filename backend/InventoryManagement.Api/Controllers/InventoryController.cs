using InventoryManagement.Api.DTOs;
using InventoryManagement.Api.Enums;
using InventoryManagement.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController(IInventoryService inventoryService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] ItemType? type,
        [FromQuery] string? comment,
        [FromQuery] Guid? userId)
    {
        var filter = new InventoryFilterDto(type, comment, userId);
        return Ok(await inventoryService.GetAllAsync(filter));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var item = await inventoryService.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInventoryItemDto dto)
    {
        var created = await inventoryService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> SoftDelete(Guid id)
    {
        var deleted = await inventoryService.SoftDeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
