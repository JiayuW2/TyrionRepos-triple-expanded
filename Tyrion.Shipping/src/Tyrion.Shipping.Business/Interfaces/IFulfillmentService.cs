using System.Collections.Generic;
using Tyrion.Shipping.Data.Entities;

namespace Tyrion.Shipping.Business.Interfaces
{
    public interface IFulfillmentService
    {
        Shipment FulfillOrder(int orderId);

        IEnumerable<Shipment> GetPendingFulfillments();

        string GetFulfillmentStatus(int orderId);
    }
}
