namespace InventoryManagement.Api.DTOs;

public record UserDto(Guid Id, string FirstName, string LastName);

public record CreateUserDto(string FirstName, string LastName);
