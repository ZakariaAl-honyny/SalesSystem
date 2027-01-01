namespace AccountingLab.Business.Requests;

public class UpdateAccountRequest
{
    public string NameAr { get; set; } = string.Empty;
    public bool IsLeaf { get; set; }
    public string? Description { get; set; }
}
