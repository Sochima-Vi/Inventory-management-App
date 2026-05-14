using InventoryManagement.Api.Data;
using InventoryManagement.Api.DTOs;
using InventoryManagement.Api.Interfaces;
using InventoryManagement.Api.Mappers;
using InventoryManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Api.Services;

public class InventoryService(AppDbContext db) : IInventoryService
{
    public async Task<List<InventoryItemDto>> GetAllAsync(InventoryFilterDto filter)
    {
        var query = db.InventoryItems
            .Include(i => i.User)
            .AsQueryable();

        if (filter.Type.HasValue)
            query = query.Where(i => i.Type == filter.Type.Value);

        if (!string.IsNullOrWhiteSpace(filter.Comment))
            query = query.Where(i => i.Comment.ToLower().Contains(filter.Comment.ToLower()));

        if (filter.UserId.HasValue)
            query = query.Where(i => i.UserId == filter.UserId.Value);

        return await query
            .OrderBy(i => i.Type)
            .ThenBy(i => i.PurchaseDate)
            .Select(i => i.ToDto())
            .ToListAsync();
    }

    public async Task<InventoryItemDto?> GetByIdAsync(Guid id)
    {
        var item = await db.InventoryItems
            .Include(i => i.User)
            .FirstOrDefaultAsync(i => i.Id == id);

        return item?.ToDto();
    }

    public async Task<InventoryItemDto> CreateAsync(CreateInventoryItemDto dto)
    {
        var item = new InventoryItem
        {
            Type = dto.Type,
            Comment = dto.Comment.Trim(),
            PurchaseDate = dto.PurchaseDate,
            UserId = dto.UserId
        };

        db.InventoryItems.Add(item);
        await db.SaveChangesAsync();

        await db.Entry(item).Reference(i => i.User).LoadAsync();
        return item.ToDto();
    }

    public async Task<bool> SoftDeleteAsync(Guid id)
    {
        var item = await db.InventoryItems.FindAsync(id);
        if (item is null)
            return false;

        item.IsDeleted = true;
        await db.SaveChangesAsync();
        return true;
    }
}
