namespace SalesSystem.DTO;

public record UnitDto(
    int Id,
    string Name,
    string? Symbol,
    bool IsActive,
    string? CreatedByUserName = null,
    string? UpdatedByUserName = null);
