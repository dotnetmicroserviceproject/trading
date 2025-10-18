using System;

namespace Play.Trading.Service
{
    public record PurchaseRequested(
        Guid UserId, Guid ProductId, int Quantity, Guid CorrrelationId
        );
    public record GetPurchaseState(Guid CorrelationId);
}
