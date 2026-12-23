namespace SalesSystem.Common.Helpers;

/// <summary>
/// RULE-N169/N172 + RULE-N210 (قرار المالك 2026-12-23) — البيت الواحد لقاعدة اختيار دفعة الصرف:
/// FEFO إذا كانت أي دفعة متبقية تحمل <c>ExpiryDate</c> (تصاعدياً ثم <c>Id</c>، وبلا تاريخ آخراً)،
/// وإلا FIFO بـ<c>Id</c> — بلا شرط إعداد. يستهلكه الباك-إند والمحاكاة معاً؛ ممنوع نسخ القاعدة في ملف آخر.
/// </summary>
public static class FefoFifoOrder
{
    /// <summary>هل تنطبق قاعدة FEFO؟ (أي دفعة في المجموعة تحمل تاريخ انتهاء)</summary>
    public static bool UsesFefo<T>(IEnumerable<T> batches, Func<T, DateOnly?> expiryDate)
        => batches.Any(b => expiryDate(b).HasValue);

    /// <summary>
    /// ترتيب الدفعات لأولوية الصرف وبيان هل انطبقت FEFO (نداء واحد — بلا حساب مزدوج):
    /// FEFO (تاريخ الانتهاء تصاعدياً ثم Id، وبلا تاريخ **آخراً** بعلَم صريح لا بقيمة حراسة) إذا انطبقت
    /// <see cref="UsesFefo{T}"/>، وإلا FIFO بـId.
    /// </summary>
    public static (bool UsesFefo, List<T> Batches) OrderForDispatch<T>(
        IEnumerable<T> batches,
        Func<T, DateOnly?> expiryDate,
        Func<T, int> id)
    {
        var list = batches as IReadOnlyCollection<T> ?? batches.ToList();
        if (list.Count == 0)
            return (false, new List<T>());

        var useFefo = UsesFefo(list, expiryDate);
        return useFefo
            ? (true, list.OrderBy(b => expiryDate(b).HasValue ? 0 : 1)
                         .ThenBy(b => expiryDate(b))
                         .ThenBy(id)
                         .ToList())
            : (false, list.OrderBy(id).ToList());
    }
}
