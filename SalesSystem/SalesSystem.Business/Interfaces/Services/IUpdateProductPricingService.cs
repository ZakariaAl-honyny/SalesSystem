using SalesSystem.DTO.Common;

namespace SalesSystem.Business.Interfaces.Services;

public interface IUpdateProductPricingService
{
    Result UpdateFromPurchase(
        UpdatePricingRequest request);
}

public record UpdatePricingRequest(
    int ProductUnitId,
    decimal NewPurchaseCost,
    decimal NewQuantityPurchased,
    decimal? NewSalesPrice,
    int InvoiceId,
    int ChangedBy
);
