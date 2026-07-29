namespace Tyrion.Customers.Business.Models
{
    public class CustomerSearchCriteria
    {
        public string NameQuery { get; set; }

        public string Email { get; set; }

        public bool? IsActive { get; set; }
    }
}
