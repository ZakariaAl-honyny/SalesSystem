using SalesSystem.DTO;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// ربط بنود مرتجعات المبيعات المحاكاة ببنود الفاتورة الأصلية (SalesInvoiceLineId) دون تغيير عقد
/// <see cref="SalesReturnItemDto"/> (F-10-2/F-10-4 — تجميع الكميات المرتجعة بالبند لا بالصنف).
/// يُملأ عند إنشاء المرتجع في <see cref="MockSalesReturnDesktopService"/> ويُقرأ في التجميع التراكمي.
/// </summary>
internal static class MockSalesReturnLineLinks
{
    // returnId → معرّف البند الأصلي لكل عنصر في SalesReturnDto.Items (بنفس ترتيب القائمة)
    private static readonly Dictionary<int, List<int>> _byReturnId = new();

    /// <summary>يحفظ معرّفات بنود الفاتورة الأصلية لبنود مرتجع أُنشئ في المحاكاة.</summary>
    public static void Set(int returnId, IReadOnlyList<int> lineIds)
        => _byReturnId[returnId] = lineIds.ToList();

    /// <summary>
    /// معرّف البند الأصلي لعنصر المرتجع: من الربط المحفوظ إن وُجد، وإلا يُستنتج من بند الفاتورة
    /// المطابق (الصنف + السعر ثم الصنف وحده — بيانات أولية سابقة لا تحمل المعرّف)، وإلا 0.
    /// </summary>
    public static int LineIdAt(SalesReturnDto salesReturn, int itemIndex, IReadOnlyList<SalesInvoiceLineDto> invoiceLines)
    {
        var items = salesReturn.Items ?? Array.Empty<SalesReturnItemDto>();
        if (itemIndex < 0 || itemIndex >= items.Count) return 0;

        if (_byReturnId.TryGetValue(salesReturn.Id, out var ids) && itemIndex < ids.Count)
            return ids[itemIndex];

        var item = items[itemIndex];
        var match = invoiceLines.FirstOrDefault(l => l.ProductId == item.ProductId && l.UnitPrice == item.UnitPrice)
                    ?? invoiceLines.FirstOrDefault(l => l.ProductId == item.ProductId);
        return match?.Id ?? 0;
    }
}
