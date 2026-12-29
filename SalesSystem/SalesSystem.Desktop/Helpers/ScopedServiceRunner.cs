using Microsoft.Extensions.DependencyInjection;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// ينفّذ عملية بيانات داخل <see cref="IServiceScope"/> مستقل من <see cref="IServiceScopeFactory"/>
/// فلا تتشارك العمليات المتوازية نفس <c>SalesDbContext</c> (قرار المالك — Scope لكل عملية).
/// لا منطق عمل هنا: إنشاء نطاق · تنفيذ الإجراء · انتظاره · تصريف النطاق.
/// </summary>
public static class ScopedServiceRunner
{
    /// <summary>
    /// ينشئ نطاقاً جديداً وينفّذ <paramref name="action"/> بمُزوّد خدمات النطاق ثم يُعيد النتيجة
    /// بعد اكتمال الانتظار (لا يُصرَّف النطاق قبل انتهاء العملية).
    /// </summary>
    public static async Task<T> RunAsync<T>(
        IServiceScopeFactory scopeFactory,
        Func<IServiceProvider, Task<T>> action)
    {
        ArgumentNullException.ThrowIfNull(scopeFactory);
        ArgumentNullException.ThrowIfNull(action);

        using var scope = scopeFactory.CreateScope();
        return await action(scope.ServiceProvider);
    }
}
