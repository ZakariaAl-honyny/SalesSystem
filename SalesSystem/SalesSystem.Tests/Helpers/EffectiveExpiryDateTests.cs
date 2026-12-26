using SalesSystem.Business.Helpers;

namespace SalesSystem.Tests.Helpers;

/// <summary>
/// اختبارات G5-05 — بيت حكم RULE-N217: تاريخ الانتهاء يُمرَّر فقط للصنف «ينتهي؟ = نعم».
/// </summary>
public class EffectiveExpiryDateTests
{
    private static readonly DateTime SampleExpiry = new(2027, 3, 15);

    [Fact]
    public void Resolve_WhenProductTracksExpiry_KeepsDateTime()
    {
        Assert.Equal(SampleExpiry, EffectiveExpiryDate.Resolve(true, SampleExpiry));
    }

    [Fact]
    public void Resolve_WhenProductDoesNotTrackExpiry_ReturnsNullDateTime()
    {
        Assert.Null(EffectiveExpiryDate.Resolve(false, SampleExpiry));
    }

    [Fact]
    public void Resolve_WhenTrackExpiryUnknown_ReturnsNullDateTime()
    {
        Assert.Null(EffectiveExpiryDate.Resolve(null, SampleExpiry));
    }

    [Fact]
    public void Resolve_WhenProductTracksExpiry_KeepsDateOnly()
    {
        var expiry = new DateOnly(2027, 3, 15);

        Assert.Equal(expiry, EffectiveExpiryDate.Resolve(true, expiry));
    }

    [Fact]
    public void Resolve_WhenProductDoesNotTrackExpiry_ReturnsNullDateOnly()
    {
        var expiry = new DateOnly(2027, 3, 15);

        Assert.Null(EffectiveExpiryDate.Resolve(false, expiry));
    }

    [Fact]
    public void Resolve_WhenProductTracksExpiryButDateMissing_ReturnsNull()
    {
        Assert.Null(EffectiveExpiryDate.Resolve(true, (DateTime?)null));
        Assert.Null(EffectiveExpiryDate.Resolve(true, (DateOnly?)null));
    }
}
