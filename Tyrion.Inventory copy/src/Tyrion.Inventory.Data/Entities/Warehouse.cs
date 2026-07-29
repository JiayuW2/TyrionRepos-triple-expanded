using Tyrion.Core.Data.Entities;

namespace Tyrion.Inventory.Data.Entities
{
    public class Warehouse : BaseEntity
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public string Street { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string ZipCode { get; set; }

        public string Country { get; set; }

        public bool IsActive { get; set; }

        public int Capacity { get; set; }
    }
}
