using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Tyrion.Customers.Business;

namespace Tyrion.WebForms.Customers
{
    public partial class CustomerList : Page
    {
        // TODO: Wire up DI container for proper dependency injection
        private ICustomerService CustomerService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO: Replace with DI container resolution
            // CustomerService = ServiceLocator.Resolve<ICustomerService>();

            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            // TODO: Uncomment when services are wired up
            // var customers = CustomerService.GetAll();
            // gvCustomers.DataSource = customers;
            // gvCustomers.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();

            // TODO: Uncomment when services are wired up
            // var customers = CustomerService.Search(searchTerm);
            // gvCustomers.DataSource = customers;
            // gvCustomers.DataBind();
        }

        protected void gvCustomers_Sorting(object sender, GridViewSortEventArgs e)
        {
            // TODO: Implement sorting logic
            // var customers = CustomerService.GetAll();
            // Apply sort expression and direction
            // gvCustomers.DataSource = sortedCustomers;
            // gvCustomers.DataBind();
        }

        protected void gvCustomers_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvCustomers.PageIndex = e.NewPageIndex;
            BindGrid();
        }
    }
}
