namespace SalesSystem.DTO;

public record CategoryDto(
    int Id,
    string Name,
    string? Description,
    bool IsActive,
    string? CreatedByUserName = null,
    string? UpdatedByUserName = null);
