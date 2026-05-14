using InventoryManagement.Api.DTOs;

namespace InventoryManagement.Api.Interfaces;

public interface IExportService
{
    byte[] ExportToPdf(List<InventoryItemDto> items, int templateId);
}
