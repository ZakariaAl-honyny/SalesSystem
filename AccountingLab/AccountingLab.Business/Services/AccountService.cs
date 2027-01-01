using AccountingLab.Business.Common;
using AccountingLab.Business.DTOs;
using AccountingLab.Business.Interfaces;
using AccountingLab.Business.Requests;
using AccountingLab.Data;
using AccountingLab.Domain;
using AccountingLab.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AccountingLab.Business.Services;

public class AccountService : IAccountService
{
    private readonly IDbContextFactory<AccountingDbContext> _factory;

    public AccountService(IDbContextFactory<AccountingDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<Result<IReadOnlyList<AccountDto>>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        try
        {
            await using var db = await _factory.CreateDbContextAsync(ct);

            var query = db.Accounts.AsNoTracking();
            if (!includeInactive)
                query = query.Where(a => a.IsActive);

            var accounts = await query
                .OrderBy(a => a.AccountCode)
                .ToListAsync(ct);

            return Result<IReadOnlyList<AccountDto>>.Success(accounts.Select(ToDto).ToList());
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<AccountDto>>.Failure("تعذر تحميل دليل الحسابات");
        }
    }

    public async Task<Result<AccountDto>> CreateAsync(CreateAccountRequest request, CancellationToken ct = default)
    {
        try
        {
            if (request == null)
                return Result<AccountDto>.Failure("طلب إنشاء الحساب مطلوب");

            await using var db = await _factory.CreateDbContextAsync(ct);

            var code = (request.AccountCode ?? string.Empty).Trim();

            // كود الحساب فريد عبر الدليل كله — بما فيه الحسابات المعطّلة.
            var codeExists = await db.Accounts.AnyAsync(a => a.AccountCode == code, ct);
            if (codeExists)
                return Result<AccountDto>.Failure("كود الحساب مستخدم بالفعل");

            Account? parent = null;
            byte level = 1;
            if (request.ParentId.HasValue)
            {
                parent = await db.Accounts.FirstOrDefaultAsync(a => a.Id == request.ParentId.Value, ct);
                if (parent == null)
                    return Result<AccountDto>.Failure("الحساب الأب غير موجود");
                if (!parent.IsActive)
                    return Result<AccountDto>.Failure("الحساب الأب معطّل");

                // إضافة ابن تجعل الأب رئيسياً — لا يجوز إن كان له حركات مسجّلة.
                var parentHasLines = await db.JournalEntryLines.AnyAsync(l => l.AccountId == parent.Id, ct);
                if (parentHasLines)
                    return Result<AccountDto>.Failure("لا يمكن إضافة حساب فرعي تحت حساب له حركات مسجّلة");

                // الشجرة تعليمية بعمق أقصى 10 مستويات.
                if (parent.Level + 1 > 10)
                    return Result<AccountDto>.Failure("لا يمكن تجاوز 10 مستويات");

                level = (byte)(parent.Level + 1);
            }

            var account = Account.Create(code, request.NameAr, request.Nature, request.ParentId, level, request.IsLeaf, request.Description);

            // الأب يصير حساباً رئيسياً بمجرد أن يُضاف إليه ابن.
            parent?.MarkAsParent();

            db.Accounts.Add(account);
            await db.SaveChangesAsync(ct);

            return Result<AccountDto>.Success(ToDto(account));
        }
        catch (DomainException ex)
        {
            return Result<AccountDto>.Failure(ex.Message);
        }
        catch (Exception)
        {
            return Result<AccountDto>.Failure("تعذر إنشاء الحساب");
        }
    }

    public async Task<Result<AccountDto>> UpdateAsync(int id, UpdateAccountRequest request, CancellationToken ct = default)
    {
        try
        {
            if (request == null)
                return Result<AccountDto>.Failure("طلب تعديل الحساب مطلوب");

            await using var db = await _factory.CreateDbContextAsync(ct);

            // نحتاج الأبناء والحركات لأن الكيان يرفض تحويل حساب له أبناء إلى فرعي
            // أو جعل حساب له حركات مسجّلة رئيسياً.
            var account = await db.Accounts
                .Include(a => a.Children)
                .Include(a => a.JournalLines)
                .FirstOrDefaultAsync(a => a.Id == id, ct);

            if (account == null)
                return Result<AccountDto>.Failure("الحساب غير موجود");

            account.Update(request.NameAr, request.IsLeaf, request.Description);
            await db.SaveChangesAsync(ct);

            return Result<AccountDto>.Success(ToDto(account));
        }
        catch (DomainException ex)
        {
            return Result<AccountDto>.Failure(ex.Message);
        }
        catch (Exception)
        {
            return Result<AccountDto>.Failure("تعذر تعديل الحساب");
        }
    }

    public async Task<Result> DeactivateAsync(int id, CancellationToken ct = default)
    {
        try
        {
            await using var db = await _factory.CreateDbContextAsync(ct);

            var account = await db.Accounts.FirstOrDefaultAsync(a => a.Id == id, ct);
            if (account == null)
                return Result.Failure("الحساب غير موجود");

            // حساب له حركات مسجّلة يبقى نشطاً حفاظاً على سلامة التقارير التاريخية.
            var hasLines = await db.JournalEntryLines.AnyAsync(l => l.AccountId == id, ct);
            if (hasLines)
                return Result.Failure("لا يمكن تعطيل حساب له حركات مسجّلة");

            var hasActiveChildren = await db.Accounts.AnyAsync(a => a.ParentId == id && a.IsActive, ct);
            if (hasActiveChildren)
                return Result.Failure("لا يمكن تعطيل حساب له حسابات فرعية نشطة");

            account.Deactivate();
            await db.SaveChangesAsync(ct);

            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
        catch (Exception)
        {
            return Result.Failure("تعذر تعطيل الحساب");
        }
    }

    public async Task<Result> ActivateAsync(int id, CancellationToken ct = default)
    {
        try
        {
            await using var db = await _factory.CreateDbContextAsync(ct);

            var account = await db.Accounts.FirstOrDefaultAsync(a => a.Id == id, ct);
            if (account == null)
                return Result.Failure("الحساب غير موجود");

            if (account.ParentId.HasValue)
            {
                var parent = await db.Accounts.AsNoTracking()
                    .FirstOrDefaultAsync(a => a.Id == account.ParentId.Value, ct);
                if (parent != null && !parent.IsActive)
                    return Result.Failure("لا يمكن تنشيط حساب تحت حساب أب معطّل");
            }

            account.Activate();
            await db.SaveChangesAsync(ct);

            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
        catch (Exception)
        {
            return Result.Failure("تعذر تنشيط الحساب");
        }
    }

    private static AccountDto ToDto(Account account) => new()
    {
        Id = account.Id,
        AccountCode = account.AccountCode,
        NameAr = account.NameAr,
        Nature = account.Nature,
        ParentId = account.ParentId,
        Level = account.Level,
        IsLeaf = account.IsLeaf,
        IsActive = account.IsActive,
        Description = account.Description
    };
}
