using InventoryManagement.Api.Enums;

namespace InventoryManagement.Api.DTOs;

public record InventoryItemDto(
    Guid Id,
    ItemType Type,
    string TypeLabel,
    string Comment,
    DateTime PurchaseDate,
    Guid? UserId,
    string? UserFullName,
    bool IsDeleted
);

public record CreateInventoryItemDto(
    ItemType Type,
    string Comment,
    DateTime PurchaseDate,
    Guid? UserId
);

public record InventoryFilterDto(
    ItemType? Type,
    string? Comment,
    Guid? UserId
);
