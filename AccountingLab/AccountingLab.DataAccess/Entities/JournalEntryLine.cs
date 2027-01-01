namespace AccountingLab.Domain;

/// <summary>
/// سطر في القيد: إما مدين أو دائن — لا الاثنان معاً.
/// </summary>
public class JournalEntryLine
{
    public int Id { get; private set; }
    public int JournalEntryId { get; private set; }
    public JournalEntry? JournalEntry { get; private set; }
    public int AccountId { get; private set; }
    public Account? Account { get; private set; }
    public decimal Debit { get; private set; }
    public decimal Credit { get; private set; }
    public string? Description { get; private set; }

    public static JournalEntryLine Create(int accountId, decimal debit, decimal credit, string? description = null)
    {
        if (accountId <= 0)
            throw new DomainException("يجب اختيار الحساب");
        if (debit < 0 || credit < 0)
            throw new DomainException("المبلغ لا يكون سالباً");
        if (debit > 0 && credit > 0)
            throw new DomainException("السطر يكون مديناً أو دائناً — لا الاثنين معاً");
        if (debit == 0 && credit == 0)
            throw new DomainException("مبلغ السطر يجب أن يكون أكبر من صفر");
        if (decimal.Round(debit, 2) != debit || decimal.Round(credit, 2) != credit)
            throw new DomainException("المبلغ لا يقبل أكثر من منزلتين عشريتين");

        var desc = description?.Trim();
        if (desc != null && desc.Length > 300)
            throw new DomainException("وصف السطر لا يزيد عن 300 حرف");

        return new JournalEntryLine
        {
            AccountId = accountId,
            Debit = debit,
            Credit = credit,
            Description = desc
        };
    }
}
