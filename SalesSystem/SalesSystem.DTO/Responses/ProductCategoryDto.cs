namespace SalesSystem.DTO.Responses;

public record ProductCategoryDto(
    int Id,
    string Name,
    string? Description,
    bool IsActive,
    string? CreatedByUserName = null,
    string? UpdatedByUserName = null
);
