using System;
using System.Web.UI;
using Tyrion.Customers.Business;

namespace Tyrion.WebForms.Customers
{
    public partial class CustomerEdit : Page
    {
        // TODO: Wire up DI container for proper dependency injection
        private ICustomerService CustomerService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO: Replace with DI container resolution
            // CustomerService = ServiceLocator.Resolve<ICustomerService>();

            if (!IsPostBack)
            {
                string idParam = Request.QueryString["id"];
                if (!string.IsNullOrEmpty(idParam) && int.TryParse(idParam, out int customerId))
                {
                    LoadCustomer(customerId);
                }
            }
        }

        private void LoadCustomer(int customerId)
        {
            // TODO: Uncomment when services are wired up
            // var customer = CustomerService.GetById(customerId);
            // if (customer != null)
            // {
            //     hfCustomerId.Value = customer.CustomerId.ToString();
            //     txtFirstName.Text = customer.FirstName;
            //     txtLastName.Text = customer.LastName;
            //     txtEmail.Text = customer.Email;
            //     txtPhone.Text = customer.Phone;
            //     txtAddress.Text = customer.Address;
            //     lblPageTitle.Text = "Edit Customer";
            // }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            // TODO: Uncomment when services are wired up
            // int customerId = int.Parse(hfCustomerId.Value);
            // if (customerId == 0)
            // {
            //     // Create new customer
            //     var customer = new Customer
            //     {
            //         FirstName = txtFirstName.Text.Trim(),
            //         LastName = txtLastName.Text.Trim(),
            //         Email = txtEmail.Text.Trim(),
            //         Phone = txtPhone.Text.Trim(),
            //         Address = txtAddress.Text.Trim()
            //     };
            //     CustomerService.Create(customer);
            //     lblMessage.Text = "Customer created successfully.";
            // }
            // else
            // {
            //     // Update existing customer
            //     var customer = CustomerService.GetById(customerId);
            //     customer.FirstName = txtFirstName.Text.Trim();
            //     customer.LastName = txtLastName.Text.Trim();
            //     customer.Email = txtEmail.Text.Trim();
            //     customer.Phone = txtPhone.Text.Trim();
            //     customer.Address = txtAddress.Text.Trim();
            //     CustomerService.Update(customer);
            //     lblMessage.Text = "Customer updated successfully.";
            // }
            // lblMessage.Visible = true;
        }
    }
}
