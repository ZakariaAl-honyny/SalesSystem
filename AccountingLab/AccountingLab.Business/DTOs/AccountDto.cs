using AccountingLab.Domain.Enums;

namespace AccountingLab.Business.DTOs;

public class AccountDto
{
    public int Id { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public AccountNature Nature { get; set; }
    public int? ParentId { get; set; }
    public byte Level { get; set; }
    public bool IsLeaf { get; set; }
    public bool IsActive { get; set; }
    public string? Description { get; set; }

    public string DisplayName => $"{AccountCode} - {NameAr}";
}
