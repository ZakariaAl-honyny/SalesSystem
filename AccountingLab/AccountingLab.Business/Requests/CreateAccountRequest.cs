using AccountingLab.Domain.Enums;

namespace AccountingLab.Business.Requests;

public class CreateAccountRequest
{
    public string AccountCode { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public AccountNature Nature { get; set; }
    public int? ParentId { get; set; }
    public bool IsLeaf { get; set; } = true;
    public string? Description { get; set; }
}
