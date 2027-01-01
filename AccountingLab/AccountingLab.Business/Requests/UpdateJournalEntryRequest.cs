using AccountingLab.Domain.Enums;

namespace AccountingLab.Business.Requests;

public class UpdateJournalEntryRequest
{
    public DateTime EntryDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public JournalEntryType EntryType { get; set; } = JournalEntryType.Manual;
    public List<JournalEntryLineRequest> Lines { get; set; } = new();
}
