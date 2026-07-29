using Tyrion.Core.Data.Entities;

namespace Tyrion.Customers.Data.Entities
{
    public class CustomerPreference : BaseEntity
    {
        public int CustomerId { get; set; }

        public string PreferenceKey { get; set; }

        public string PreferenceValue { get; set; }
    }
}
