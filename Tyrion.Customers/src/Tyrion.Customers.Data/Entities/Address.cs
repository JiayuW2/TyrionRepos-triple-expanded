using Tyrion.Core.Data.Entities;

namespace Tyrion.Customers.Data.Entities
{
    public class Address : BaseEntity
    {
        public int CustomerId { get; set; }

        public string Street { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string ZipCode { get; set; }

        public string Country { get; set; }

        public bool IsDefault { get; set; }
    }
}
