using InventoryManagement.Api.DTOs;
using InventoryManagement.Api.Enums;
using InventoryManagement.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExportController(IInventoryService inventoryService, IExportService exportService) : ControllerBase
{
    [HttpGet("pdf")]
    public async Task<IActionResult> ExportPdf(
        [FromQuery] int template = 1,
        [FromQuery] ItemType? type = null,
        [FromQuery] string? comment = null,
        [FromQuery] Guid? userId = null)
    {
        if (template is not (1 or 2))
            return BadRequest("Template must be 1 or 2.");

        var filter = new InventoryFilterDto(type, comment, userId);
        var items = await inventoryService.GetAllAsync(filter);

        // only active items go into exports
        var activeItems = items.Where(i => !i.IsDeleted).ToList();

        var pdf = exportService.ExportToPdf(activeItems, template);
        var filename = $"inventory-template{template}-{DateTime.Now:yyyyMMdd}.pdf";

        return File(pdf, "application/pdf", filename);
    }
}
