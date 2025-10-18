using MassTransit;
using System;

namespace Play.Trading.Service.StateMachines
{
    public class PurchaseState : SagaStateMachineInstance, ISagaVersion
    {
        public Guid CorrelationId { get; set; }

        public string CurrentState {  get; set; }

        public Guid UserId { get; set; }

        public Guid ProductId { get; set; }

        public int Quantity { get; set; }

        public DateTimeOffset Received { get; set; }

        public decimal PurchaseTotal { get; set; }

        public DateTimeOffset LastUpdated { get; set; }

        public string ErrorMessage { get; set; }

        //usedonly for mongodb
        public int Version { get; set; }
    }
}
