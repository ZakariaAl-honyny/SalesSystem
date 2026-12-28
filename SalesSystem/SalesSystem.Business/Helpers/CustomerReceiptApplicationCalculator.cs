using Microsoft.EntityFrameworkCore;
using SalesSystem.Business.Interfaces;
using SalesSystem.Common.Enums;

namespace SalesSystem.Business.Helpers;

/// <summary>
/// البيت الواحد لحساب المدفوع/المتبقي الفعلي لفاتورة البيع (RULE-N169/N172 — TASK-086 §16):
/// <c>SalesInvoice.PaidAmount</c> المخزَّن = المبلغ المدفوع عند إنشاء الفاتورة فقط،
/// وتخصيصات سندات القبض (<c>CustomerReceiptApplications</c>) لا تُضاف إليه ولا تُطرح منه.
/// القيمة الفعلية = المخزَّن + Σ تخصيصات السندات بحالة <see cref="InvoiceStatus.Posted"/> وحدها؛
/// وتخصيصات السندات الملغاة (أو المسودة) لا تُخصم من متبقي الفاتورة.
/// <para>TASK-084 (R-20 — «العكس المرتبط بالفاتورة»): تُخصم <b>العكوس المُرحَّلة</b> المرتبطة بالفاتورة
/// (<c>CashReversal.OriginalInvoiceId</c> · الاتجاه <see cref="CashReversalDirection.CustomerReceiptReversal"/>)
/// من المخصص المُرحَّل — فعكس 5,000 من قبض 10,000 على الفاتورة يُنقص المدفوع الفعلي 5,000 ويزيد المتبقي الفعلي 5,000.</para>
/// نظير حرفي لـ<c>SupplierPaymentApplicationCalculator</c> في المشتريات.
/// </summary>
public static class CustomerReceiptApplicationCalculator
{
    /// <summary>
    /// صافي المخصص لكل فاتورة بيع من سندات القبض المرحّلة بعد خصم العكوس المرحّلة المرتبطة بها (استعلامان).
    /// </summary>
    public static async Task<Dictionary<int, decimal>> GetPostedAppliedByInvoiceAsync(
        IUnitOfWork uow, IReadOnlyCollection<int> invoiceIds, CancellationToken ct = default)
    {
        var ids = invoiceIds?.Distinct().ToList() ?? new List<int>();
        if (ids.Count == 0)
            return new Dictionary<int, decimal>();

        var applications = await uow.CustomerReceiptApplications.ToListAsync(
            a => ids.Contains(a.SalesInvoiceId)
                 && a.CustomerReceipt != null
                 && a.CustomerReceipt.Status == InvoiceStatus.Posted,
            q => q.Include(a => a.CustomerReceipt),
            ct);

        var applied = applications
            .GroupBy(a => a.SalesInvoiceId)
            .ToDictionary(g => g.Key, g => FinancialRounding.Money(g.Sum(a => a.AppliedAmount)));

        var reversed = await GetPostedReversedByInvoiceAsync(uow, ids, ct);

        var net = new Dictionary<int, decimal>();
        foreach (var invoiceId in applied.Keys.Union(reversed.Keys))
            net[invoiceId] = NetApplied(applied.GetValueOrDefault(invoiceId, 0m), reversed.GetValueOrDefault(invoiceId, 0m));
        return net;
    }

    /// <summary>مجموع العكوس المُرحَّلة المرتبطة بكل فاتورة (اتجاه عكس سند قبض عميل) — استعلام واحد.</summary>
    public static async Task<Dictionary<int, decimal>> GetPostedReversedByInvoiceAsync(
        IUnitOfWork uow, IReadOnlyCollection<int> invoiceIds, CancellationToken ct = default)
    {
        var ids = invoiceIds?.Distinct().ToList() ?? new List<int>();
        if (ids.Count == 0)
            return new Dictionary<int, decimal>();

        var reversals = await uow.CashReversals.ToListAsync(
            r => r.Direction == CashReversalDirection.CustomerReceiptReversal
                 && r.Status == InvoiceStatus.Posted
                 && r.OriginalInvoiceId.HasValue
                 && ids.Contains(r.OriginalInvoiceId.Value),
            null, ct);

        return reversals
            .GroupBy(r => r.OriginalInvoiceId!.Value)
            .ToDictionary(g => g.Key, g => FinancialRounding.Money(g.Sum(r => r.Amount)));
    }

    /// <summary>مجموع المخصص الصافي لفاتورة بيع واحدة من سندات القبض المرحّلة بعد العكوس المرحّلة.</summary>
    public static async Task<decimal> GetPostedAppliedAsync(
        IUnitOfWork uow, int invoiceId, CancellationToken ct = default)
    {
        var byInvoice = await GetPostedAppliedByInvoiceAsync(uow, new[] { invoiceId }, ct);
        return byInvoice.GetValueOrDefault(invoiceId, 0m);
    }

    /// <summary>صافي المخصص المُرحَّل بعد خصم العكوس المُرحَّلة (بحد أدنى صفر).</summary>
    public static decimal NetApplied(decimal postedApplied, decimal postedReversed)
        => Math.Max(0m, FinancialRounding.Money(postedApplied - postedReversed));

    /// <summary>المدفوع الفعلي = المخزَّن عند الإنشاء + صافي المخصصات المرحّلة (بعد العكوس المرحّلة).</summary>
    public static decimal EffectivePaid(decimal storedPaidAmount, decimal postedApplied)
        => FinancialRounding.Money(storedPaidAmount + postedApplied);

    /// <summary>المتبقي الفعلي = NetTotal − المدفوع الفعلي (بحد أدنى صفر).</summary>
    public static decimal EffectiveRemaining(decimal netTotal, decimal storedPaidAmount, decimal postedApplied)
        => Math.Max(0m, FinancialRounding.Money(netTotal - EffectivePaid(storedPaidAmount, postedApplied)));
}
