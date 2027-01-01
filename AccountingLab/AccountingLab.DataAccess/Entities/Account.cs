using AccountingLab.Domain.Enums;

namespace AccountingLab.Domain;

/// <summary>
/// حساب في دليل الحسابات (شجرة): رئيسي (له أبناء) أو فرعي (تُسجَّل عليه القيود).
/// </summary>
public class Account
{
    public int Id { get; private set; }
    public string AccountCode { get; private set; } = string.Empty;
    public string NameAr { get; private set; } = string.Empty;
    public AccountNature Nature { get; private set; }
    public int? ParentId { get; private set; }
    public Account? Parent { get; private set; }
    public List<Account> Children { get; private set; } = new();
    public byte Level { get; private set; }
    public bool IsLeaf { get; private set; }
    public bool IsActive { get; private set; } = true;
    public string? Description { get; private set; }
    public List<JournalEntryLine> JournalLines { get; private set; } = new();

    /// <summary>
    /// طبيعة المدين: الأصول والمصروفات تزيد بالمدين، والباقي يزيد بالدائن.
    /// </summary>
    public bool IsDebitNature => Nature == AccountNature.Asset || Nature == AccountNature.Expense;

    public static Account Create(string accountCode, string nameAr, AccountNature nature, int? parentId, byte level, bool isLeaf, string? description = null)
    {
        var code = (accountCode ?? string.Empty).Trim();
        if (code.Length == 0)
            throw new DomainException("كود الحساب مطلوب");
        if (code.Length > 20)
            throw new DomainException("كود الحساب لا يزيد عن 20 حرفاً");

        var name = ValidateName(nameAr);

        if (!Enum.IsDefined(typeof(AccountNature), nature))
            throw new DomainException("طبيعة الحساب غير صحيحة");

        if (level < 1 || level > 10)
            throw new DomainException("مستوى الحساب يجب أن يكون بين 1 و 10");
        if (parentId == null && level != 1)
            throw new DomainException("الحساب بلا حساب أب يجب أن يكون في المستوى 1");
        if (parentId != null && level <= 1)
            throw new DomainException("الحساب الفرعي يجب أن يكون مستواه أكبر من 1");

        var desc = ValidateDescription(description);

        return new Account
        {
            AccountCode = code,
            NameAr = name,
            Nature = nature,
            ParentId = parentId,
            Level = level,
            IsLeaf = isLeaf,
            Description = desc,
            IsActive = true
        };
    }

    public void Update(string nameAr, bool isLeaf, string? description)
    {
        var name = ValidateName(nameAr);

        // حساب له أبناء لا يصح أن يصير فرعياً، وإلا صارت القيود تُسجَّل على حساب رئيسي.
        if (isLeaf && Children.Count > 0)
            throw new DomainException("لا يمكن جعل حساب له حسابات فرعية حساباً فرعياً");

        // حساب له حركات مسجّلة لا يصح أن يصير رئيسياً، وإلا بقيت القيود على حساب رئيسي.
        if (!isLeaf && JournalLines.Count > 0)
            throw new DomainException("لا يمكن جعل حساب له حركات مسجّلة حساباً رئيسياً");

        var desc = ValidateDescription(description);

        NameAr = name;
        IsLeaf = isLeaf;
        Description = desc;
    }

    public void MarkAsParent()
    {
        IsLeaf = false;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("الحساب معطّل بالفعل");

        IsActive = false;
    }

    public void Activate()
    {
        if (IsActive)
            throw new DomainException("الحساب نشط بالفعل");

        IsActive = true;
    }

    private static string ValidateName(string? nameAr)
    {
        var name = (nameAr ?? string.Empty).Trim();
        if (name.Length == 0)
            throw new DomainException("اسم الحساب مطلوب");
        if (name.Length > 200)
            throw new DomainException("اسم الحساب لا يزيد عن 200 حرف");

        return name;
    }

    private static string? ValidateDescription(string? description)
    {
        var desc = description?.Trim();
        if (desc != null && desc.Length > 500)
            throw new DomainException("وصف الحساب لا يزيد عن 500 حرف");

        return desc;
    }
}
