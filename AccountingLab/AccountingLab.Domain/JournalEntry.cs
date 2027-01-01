using AccountingLab.Domain.Enums;

namespace AccountingLab.Domain;

/// <summary>
/// قيد يومي مزدوج: مسودة ← مرحّل ← ملغى. لا تعديل على مرحّل، والإلغاء بقيد عكسي مرحّل.
/// </summary>
public class JournalEntry
{
    public int Id { get; private set; }
    public string EntryNumber { get; private set; } = string.Empty;
    public DateTime EntryDate { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public JournalEntryType EntryType { get; private set; }
    public JournalEntryStatus Status { get; private set; }
    public DateTime? PostedAt { get; private set; }
    public int? ReversedByEntryId { get; private set; }
    public List<JournalEntryLine> Lines { get; private set; } = new();

    public decimal TotalDebit => Lines.Sum(l => l.Debit);
    public decimal TotalCredit => Lines.Sum(l => l.Credit);

    /// <summary>
    /// التوازن على منزلتين عشريتين: فرق أقل من نصف سنت يُعدّ مساوياً.
    /// </summary>
    public bool IsBalanced => Math.Abs(TotalDebit - TotalCredit) < 0.005m;

    public static JournalEntry Create(string entryNumber, DateTime entryDate, string description, JournalEntryType entryType)
    {
        var number = (entryNumber ?? string.Empty).Trim();
        if (number.Length == 0)
            throw new DomainException("رقم القيد مطلوب");
        if (number.Length > 30)
            throw new DomainException("رقم القيد لا يزيد عن 30 حرفاً");

        var desc = ValidateDescription(description);
        ValidateDate(entryDate);
        ValidateType(entryType);

        return new JournalEntry
        {
            EntryNumber = number,
            EntryDate = entryDate.Date,
            Description = desc,
            EntryType = entryType,
            Status = JournalEntryStatus.Draft
        };
    }

    public void UpdateHeader(DateTime entryDate, string description, JournalEntryType entryType)
    {
        if (Status != JournalEntryStatus.Draft)
            throw new DomainException("لا يمكن تعديل قيد مرحّل أو ملغى");

        var desc = ValidateDescription(description);
        ValidateDate(entryDate);
        ValidateType(entryType);

        EntryDate = entryDate.Date;
        Description = desc;
        EntryType = entryType;
    }

    public void ClearLines()
    {
        EnsureDraftForEdit();
        Lines.Clear();
    }

    public void AddLine(int accountId, decimal debit, decimal credit, string? description = null)
    {
        EnsureDraftForEdit();
        Lines.Add(JournalEntryLine.Create(accountId, debit, credit, description));
    }

    public void Post()
    {
        if (Status == JournalEntryStatus.Posted)
            throw new DomainException("القيد مرحّل مسبقاً");
        if (Status == JournalEntryStatus.Cancelled)
            throw new DomainException("لا يمكن ترحيل قيد ملغى");

        // قاعدة القيد المزدوج: سطران على الأقل، والمجموعان متساويان، وقيمة موجبة.
        if (Lines.Count < 2)
            throw new DomainException("القيد يحتاج سطرين على الأقل (مدين ودائن)");
        if (!IsBalanced)
            throw new DomainException($"القيد غير متوازن: مجموع المدين ({TotalDebit:N2}) لا يساوي مجموع الدائن ({TotalCredit:N2})");
        if (TotalDebit <= 0)
            throw new DomainException("مجموع المدين يجب أن يكون أكبر من صفر");

        Status = JournalEntryStatus.Posted;
        PostedAt = DateTime.Now;
    }

    public void Cancel(int reversedByEntryId)
    {
        if (Status != JournalEntryStatus.Posted)
            throw new DomainException("لا يمكن إلغاء إلا قيد مرحّل");
        if (reversedByEntryId <= 0)
            throw new DomainException("رقم القيد العكسي مطلوب");

        Status = JournalEntryStatus.Cancelled;
        ReversedByEntryId = reversedByEntryId;
    }

    private void EnsureDraftForEdit()
    {
        if (Status != JournalEntryStatus.Draft)
            throw new DomainException("لا يمكن تعديل قيد مرحّل أو ملغى");
    }

    private static void ValidateDate(DateTime entryDate)
    {
        if (entryDate == default)
            throw new DomainException("تاريخ القيد مطلوب");
    }

    private static void ValidateType(JournalEntryType entryType)
    {
        if (!Enum.IsDefined(typeof(JournalEntryType), entryType))
            throw new DomainException("نوع القيد غير صحيح");
    }

    private static string ValidateDescription(string? description)
    {
        var desc = (description ?? string.Empty).Trim();
        if (desc.Length == 0)
            throw new DomainException("وصف القيد مطلوب");
        if (desc.Length > 500)
            throw new DomainException("وصف القيد لا يزيد عن 500 حرف");

        return desc;
    }
}
