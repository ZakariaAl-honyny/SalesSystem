namespace AccountingLab.Domain;

/// <summary>
/// استثناء قواعد العمل المحاسبية — تلتقطه طبقة الخدمة وتُعيده Result.Failure برسالة عربية.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
