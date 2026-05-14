using InventoryManagement.Api.Data;
using InventoryManagement.Api.DTOs;
using InventoryManagement.Api.Enums;
using InventoryManagement.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Tests;

public class InventoryServiceTests
{
    private AppDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(opts);
    }

    [Fact]
    public async Task CreateItem_ShouldPersistAndReturnDto()
    {
        using var db = CreateDb();
        var service = new InventoryService(db);
        var dto = new CreateInventoryItemDto(ItemType.Laptop, "Test laptop", DateTime.Today, null);

        var result = await service.CreateAsync(dto);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(ItemType.Laptop, result.Type);
        Assert.Equal("Test laptop", result.Comment);
        Assert.False(result.IsDeleted);
    }

    [Fact]
    public async Task SoftDelete_ShouldMarkItemInactive()
    {
        using var db = CreateDb();
        var service = new InventoryService(db);
        var created = await service.CreateAsync(new CreateInventoryItemDto(ItemType.Phone, "old phone", DateTime.Today, null));

        var deleted = await service.SoftDeleteAsync(created.Id);
        var item = await service.GetByIdAsync(created.Id);

        Assert.True(deleted);
        Assert.True(item!.IsDeleted);
    }

    [Fact]
    public async Task SoftDelete_OnMissingItem_ReturnsFalse()
    {
        using var db = CreateDb();
        var service = new InventoryService(db);

        var result = await service.SoftDeleteAsync(Guid.NewGuid());

        Assert.False(result);
    }

    [Fact]
    public async Task GetAll_FilterByType_ReturnsOnlyMatchingItems()
    {
        using var db = CreateDb();
        var service = new InventoryService(db);
        await service.CreateAsync(new CreateInventoryItemDto(ItemType.Laptop, "laptop", DateTime.Today, null));
        await service.CreateAsync(new CreateInventoryItemDto(ItemType.Phone, "phone", DateTime.Today, null));

        var results = await service.GetAllAsync(new InventoryFilterDto(ItemType.Laptop, null, null));

        Assert.All(results, r => Assert.Equal(ItemType.Laptop, r.Type));
    }

    [Fact]
    public async Task GetAll_FilterByComment_ReturnsMatchingItems()
    {
        using var db = CreateDb();
        var service = new InventoryService(db);
        await service.CreateAsync(new CreateInventoryItemDto(ItemType.Tablet, "company tablet", DateTime.Today, null));
        await service.CreateAsync(new CreateInventoryItemDto(ItemType.Tablet, "personal tablet", DateTime.Today, null));

        var results = await service.GetAllAsync(new InventoryFilterDto(null, "company", null));

        Assert.Single(results);
        Assert.Contains("company", results[0].Comment);
    }
}

public class UserServiceTests
{
    private AppDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(opts);
    }

    [Fact]
    public async Task CreateUser_ShouldReturnDtoWithGeneratedId()
    {
        using var db = CreateDb();
        var service = new UserService(db);

        var result = await service.CreateAsync(new CreateUserDto("Jane", "Doe"));

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Jane", result.FirstName);
        Assert.Equal("Doe", result.LastName);
    }

    [Fact]
    public async Task DeleteUser_OnMissingUser_ReturnsFalse()
    {
        using var db = CreateDb();
        var service = new UserService(db);

        var result = await service.DeleteAsync(Guid.NewGuid());

        Assert.False(result);
    }

    [Fact]
    public async Task GetAll_ReturnsAllUsers_OrderedByLastName()
    {
        using var db = CreateDb();
        var service = new UserService(db);
        await service.CreateAsync(new CreateUserDto("Bob", "Zeta"));
        await service.CreateAsync(new CreateUserDto("Alice", "Alpha"));

        var users = await service.GetAllAsync();

        Assert.Equal("Alpha", users[0].LastName);
        Assert.Equal("Zeta", users[1].LastName);
    }
}
