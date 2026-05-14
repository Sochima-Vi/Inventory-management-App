using InventoryManagement.Api.DTOs;

namespace InventoryManagement.Api.Interfaces;

public interface IInventoryService
{
    Task<List<InventoryItemDto>> GetAllAsync(InventoryFilterDto filter);
    Task<InventoryItemDto?> GetByIdAsync(Guid id);
    Task<InventoryItemDto> CreateAsync(CreateInventoryItemDto dto);
    Task<bool> SoftDeleteAsync(Guid id);
}
