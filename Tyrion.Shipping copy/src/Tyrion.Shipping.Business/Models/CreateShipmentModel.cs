using System.Collections.Generic;

namespace Tyrion.Shipping.Business.Models
{
    public class CreateShipmentModel
    {
        public int OrderId { get; set; }

        public string Carrier { get; set; }

        public List<CreateShipmentItemModel> Items { get; set; }
    }

    public class CreateShipmentItemModel
    {
        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public int WarehouseId { get; set; }
    }
}
