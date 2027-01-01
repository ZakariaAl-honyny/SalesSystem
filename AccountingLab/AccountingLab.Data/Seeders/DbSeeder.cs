using AccountingLab.Domain;
using AccountingLab.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AccountingLab.Data.Seeders;

/// <summary>
/// بذر قاعدة البيانات: دليل حسابات عربي + قيود مثال مرحّلة + قيد مسودة للتجربة.
/// </summary>
public static class DbSeeder
{
    private sealed record AccountSeed(string Code, string NameAr, AccountNature Nature, string? ParentCode, bool IsLeaf);

    public static async Task SeedAsync(AccountingDbContext db, CancellationToken ct = default)
    {
        // حارس مستقل لكل جدول: الحسابات تُبذر إن كان جدولها فارغاً، والقيود تُبذر إن كان جدولها فارغاً.
        var hasAccounts = await db.Accounts.AnyAsync(ct);
        var hasEntries = await db.JournalEntries.AnyAsync(ct);
        if (hasAccounts && hasEntries)
            return;

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var ids = new Dictionary<string, int>();

        if (!hasAccounts)
        {
            // المستوى 1: الحسابات الرئيسية (لها أبناء دائماً، فلا تكون فرعية).
            await AddLevelAsync(db, 1, new[]
            {
                new AccountSeed("1", "الأصول", AccountNature.Asset, null, false),
                new AccountSeed("2", "الالتزامات", AccountNature.Liability, null, false),
                new AccountSeed("3", "حقوق الملكية", AccountNature.Equity, null, false),
                new AccountSeed("4", "الإيرادات", AccountNature.Revenue, null, false),
                new AccountSeed("5", "المصروفات", AccountNature.Expense, null, false)
            }, ids, ct);

            // المستوى 2: المجموعات (لها أبناء) والحسابات الفرعية المباشرة.
            await AddLevelAsync(db, 2, new[]
            {
                new AccountSeed("11", "الأصول المتداولة", AccountNature.Asset, "1", false),
                new AccountSeed("12", "الأصول الثابتة", AccountNature.Asset, "1", false),
                new AccountSeed("21", "الالتزامات المتداولة", AccountNature.Liability, "2", false),
                new AccountSeed("22", "الالتزامات طويلة الأجل", AccountNature.Liability, "2", false),
                new AccountSeed("31", "رأس المال", AccountNature.Equity, "3", true),
                new AccountSeed("32", "الأرباح المحتجزة", AccountNature.Equity, "3", true),
                new AccountSeed("33", "المسحوبات", AccountNature.Equity, "3", true),
                new AccountSeed("41", "إيرادات المبيعات", AccountNature.Revenue, "4", true),
                new AccountSeed("42", "إيرادات أخرى", AccountNature.Revenue, "4", true),
                new AccountSeed("51", "تكلفة البضاعة المباعة", AccountNature.Expense, "5", true),
                new AccountSeed("52", "الرواتب والأجور", AccountNature.Expense, "5", true),
                new AccountSeed("53", "إيجار المقر", AccountNature.Expense, "5", true),
                new AccountSeed("54", "الكهرباء والماء", AccountNature.Expense, "5", true),
                new AccountSeed("55", "مصروفات عمومية وإدارية", AccountNature.Expense, "5", true)
            }, ids, ct);

            // المستوى 3: الحسابات الفرعية التي تُسجَّل عليها القيود.
            await AddLevelAsync(db, 3, new[]
            {
                new AccountSeed("111", "النقدية بالصندوق", AccountNature.Asset, "11", true),
                new AccountSeed("112", "النقدية بالبنك", AccountNature.Asset, "11", true),
                new AccountSeed("113", "العملاء (المدينون)", AccountNature.Asset, "11", true),
                new AccountSeed("114", "المخزون", AccountNature.Asset, "11", true),
                new AccountSeed("115", "مصروفات مدفوعة مقدماً", AccountNature.Asset, "11", true),
                new AccountSeed("121", "الأثاث والتجهيزات", AccountNature.Asset, "12", true),
                new AccountSeed("122", "السيارات", AccountNature.Asset, "12", true),
                new AccountSeed("123", "مجمع إهلاك الأصول الثابتة", AccountNature.Asset, "12", true),
                new AccountSeed("211", "الموردون (الدائنون)", AccountNature.Liability, "21", true),
                new AccountSeed("212", "مصروفات مستحقة", AccountNature.Liability, "21", true),
                new AccountSeed("213", "ضريبة القيمة المضافة المستحقة", AccountNature.Liability, "21", true),
                new AccountSeed("221", "قروض بنكية", AccountNature.Liability, "22", true)
            }, ids, ct);
        }
        else
        {
            // الحسابات موجودة مسبقاً — نقرأ أرقامها لبناء القيود عليها.
            ids = await db.Accounts.AsNoTracking()
                .Select(a => new { a.AccountCode, a.Id })
                .ToDictionaryAsync(a => a.AccountCode, a => a.Id, ct);
        }

        if (!hasEntries)
        {
            int Id(string code) => ids.TryGetValue(code, out var id)
                ? id
                : throw new InvalidOperationException($"الحساب غير موجود في الشجرة: {code}");

            // 1) قيد افتتاحي — بداية النشاط (مدين 85,000 = دائن 85,000)
            var opening = JournalEntry.Create("JE-000001", new DateTime(2027, 1, 1), "قيد افتتاحي — بداية النشاط", JournalEntryType.Opening);
            opening.AddLine(Id("111"), 50000m, 0m, "نقدية بالصندوق");
            opening.AddLine(Id("114"), 20000m, 0m, "مخزون أول المدة");
            opening.AddLine(Id("121"), 15000m, 0m, "أثاث وتجهيزات");
            opening.AddLine(Id("31"), 0m, 70000m, "رأس المال");
            opening.AddLine(Id("221"), 0m, 15000m, "قرض بنكي");
            opening.Post();

            // 2) شراء بضاعة بتحويل بنكي
            var purchase = JournalEntry.Create("JE-000002", new DateTime(2027, 1, 3), "شراء بضاعة نقداً بتحويل بنكي", JournalEntryType.Manual);
            purchase.AddLine(Id("114"), 10000m, 0m, "شراء مخزون");
            purchase.AddLine(Id("112"), 0m, 10000m, "تحويل بنكي");
            purchase.Post();

            // 3) بيع نقدي مع تسجيل تكلفة البضاعة المباعة
            var sale = JournalEntry.Create("JE-000003", new DateTime(2027, 1, 5), "بيع بضاعة نقداً مع تسجيل التكلفة", JournalEntryType.Manual);
            sale.AddLine(Id("111"), 18000m, 0m, "مقابل بيع نقدي");
            sale.AddLine(Id("41"), 0m, 18000m, "إيراد مبيعات");
            sale.AddLine(Id("51"), 11000m, 0m, "تكلفة البضاعة المباعة");
            sale.AddLine(Id("114"), 0m, 11000m, "تخفيض المخزون");
            sale.Post();

            // 4) سداد إيجار المقر
            var rent = JournalEntry.Create("JE-000004", new DateTime(2027, 1, 7), "سداد إيجار المقر", JournalEntryType.Manual);
            rent.AddLine(Id("53"), 3000m, 0m, "إيجار المقر");
            rent.AddLine(Id("112"), 0m, 3000m, "سداد من البنك");
            rent.Post();

            // 5) صرف رواتب الموظفين
            var salaries = JournalEntry.Create("JE-000005", new DateTime(2027, 1, 10), "صرف رواتب الموظفين", JournalEntryType.Manual);
            salaries.AddLine(Id("52"), 8000m, 0m, "رواتب وأجور");
            salaries.AddLine(Id("111"), 0m, 8000m, "صرف من الصندوق");
            salaries.Post();

            // 6) فاتورة كهرباء مستحقة
            var utilities = JournalEntry.Create("JE-000006", new DateTime(2027, 1, 12), "فاتورة كهرباء مستحقة", JournalEntryType.Manual);
            utilities.AddLine(Id("54"), 600m, 0m, "كهرباء وماء");
            utilities.AddLine(Id("212"), 0m, 600m, "مصروف مستحق");
            utilities.Post();

            // 7) قيد مسودة للتجربة — يبقى بلا ترحيل
            var draft = JournalEntry.Create("JE-000007", new DateTime(2027, 1, 15), "قيد مسودة للتجربة (غير مرحّل)", JournalEntryType.Manual);
            draft.AddLine(Id("55"), 500m, 0m, "مصروف إداري");
            draft.AddLine(Id("111"), 0m, 500m, "صرف من الصندوق");

            // القيد السابع أُضيف بلا Post فيبقى مسودة (Draft)
            db.JournalEntries.AddRange(opening, purchase, sale, rent, salaries, utilities, draft);

            await db.SaveChangesAsync(ct);
        }

        await tx.CommitAsync(ct);
    }

    /// <summary>
    /// يضيف مستوى واحداً من الحسابات بعد حفظ المستوى الأعلى (للحصول على أرقام الحسابات الأب).
    /// </summary>
    private static async Task AddLevelAsync(
        AccountingDbContext db,
        byte level,
        IReadOnlyList<AccountSeed> seeds,
        Dictionary<string, int> ids,
        CancellationToken ct)
    {
        var accounts = new List<Account>(seeds.Count);

        foreach (var seed in seeds)
        {
            int? parentId = null;
            if (seed.ParentCode is not null)
            {
                if (!ids.TryGetValue(seed.ParentCode, out var pid))
                    throw new InvalidOperationException($"الحساب الأب غير موجود في الشجرة: {seed.ParentCode}");

                parentId = pid;
            }

            accounts.Add(Account.Create(seed.Code, seed.NameAr, seed.Nature, parentId, level, seed.IsLeaf));
        }

        db.Accounts.AddRange(accounts);
        await db.SaveChangesAsync(ct);

        foreach (var account in accounts)
            ids[account.AccountCode] = account.Id;
    }
}
