using InventoryManagement.Api.DTOs;
using InventoryManagement.Api.Enums;
using InventoryManagement.Api.Models;

namespace InventoryManagement.Api.Mappers;

public static class InventoryMapper
{
    public static UserDto ToDto(this User user) =>
        new(user.Id, user.FirstName, user.LastName);

    public static InventoryItemDto ToDto(this InventoryItem item) =>
        new(
            item.Id,
            item.Type,
            item.Type.ToLabel(),
            item.Comment,
            item.PurchaseDate,
            item.UserId,
            item.User is not null ? $"{item.User.FirstName} {item.User.LastName}" : null,
            item.IsDeleted
        );

    public static string ToLabel(this ItemType type) => type switch
    {
        ItemType.Tablet => "Tablet",
        ItemType.Phone => "Phone",
        ItemType.SimCard => "SIM Card",
        ItemType.Laptop => "Laptop",
        _ => type.ToString()
    };
}
