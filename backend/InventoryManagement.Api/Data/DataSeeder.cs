using InventoryManagement.Api.Enums;
using InventoryManagement.Api.Models;

namespace InventoryManagement.Api.Data;

public static class DataSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.Users.Any())
            return;

        var users = new List<User>
        {
            new() { FirstName = "Alice", LastName = "Johnson" },
            new() { FirstName = "Bob", LastName = "Smith" },
            new() { FirstName = "Carol", LastName = "Williams" },
            new() { FirstName = "David", LastName = "Brown" },
        };

        context.Users.AddRange(users);
        context.SaveChanges();

        var items = new List<InventoryItem>
        {
            new() { Type = ItemType.Laptop, Comment = "Dell XPS 15, assigned for dev work", PurchaseDate = new DateTime(2023, 3, 10), UserId = users[0].Id },
            new() { Type = ItemType.Phone, Comment = "iPhone 14 Pro, company phone", PurchaseDate = new DateTime(2023, 6, 1), UserId = users[0].Id },
            new() { Type = ItemType.SimCard, Comment = "Tele2 business SIM", PurchaseDate = new DateTime(2023, 6, 1), UserId = users[0].Id },
            new() { Type = ItemType.Tablet, Comment = "iPad Air 5th gen", PurchaseDate = new DateTime(2022, 11, 20), UserId = users[1].Id },
            new() { Type = ItemType.Laptop, Comment = "MacBook Pro M2", PurchaseDate = new DateTime(2023, 1, 15), UserId = users[1].Id },
            new() { Type = ItemType.Phone, Comment = "Samsung Galaxy S23", PurchaseDate = new DateTime(2023, 4, 5), UserId = users[2].Id },
            new() { Type = ItemType.SimCard, Comment = "Omnitel data SIM", PurchaseDate = new DateTime(2022, 9, 14), UserId = users[2].Id },
            new() { Type = ItemType.Laptop, Comment = "Lenovo ThinkPad X1", PurchaseDate = new DateTime(2021, 8, 30), UserId = users[3].Id },
            new() { Type = ItemType.Tablet, Comment = "Samsung Galaxy Tab S8, spare", PurchaseDate = new DateTime(2022, 7, 7), UserId = null },
            new() { Type = ItemType.Phone, Comment = "Old Huawei, decommissioned", PurchaseDate = new DateTime(2020, 2, 18), UserId = null, IsDeleted = true },
        };

        context.InventoryItems.AddRange(items);
        context.SaveChanges();
    }
}
