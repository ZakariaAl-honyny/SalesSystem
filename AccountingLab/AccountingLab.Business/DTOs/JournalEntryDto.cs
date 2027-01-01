using AccountingLab.Domain.Enums;

namespace AccountingLab.Business.DTOs;

public class JournalEntryDto
{
    public int Id { get; set; }
    public string EntryNumber { get; set; } = string.Empty;
    public DateTime EntryDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public JournalEntryType EntryType { get; set; }
    public JournalEntryStatus Status { get; set; }
    public DateTime? PostedAt { get; set; }
    public int? ReversedByEntryId { get; set; }
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
    public List<JournalEntryLineDto> Lines { get; set; } = new();
}
