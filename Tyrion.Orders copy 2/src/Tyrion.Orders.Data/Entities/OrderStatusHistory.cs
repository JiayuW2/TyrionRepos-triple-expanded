using Tyrion.Core.Data.Entities;

namespace Tyrion.Orders.Data.Entities
{
    public class OrderStatusHistory : BaseEntity
    {
        public int OrderId { get; set; }

        public string FromStatus { get; set; }

        public string ToStatus { get; set; }

        public string ChangedBy { get; set; }

        public string Notes { get; set; }
    }
}
