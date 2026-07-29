using System;
using System.Web.UI;
using Tyrion.Orders.Business;
using Tyrion.Customers.Business;
using Tyrion.Products.Business;

namespace Tyrion.WebForms
{
    public partial class Default : Page
    {
        // TODO: Wire up DI container (e.g., Unity, Autofac) for proper dependency injection
        // WebForms does not natively support constructor injection
        private IOrderService OrderService { get; set; }
        private ICustomerService CustomerService { get; set; }
        private IProductService ProductService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO: Replace with DI container resolution
            // OrderService = ServiceLocator.Resolve<IOrderService>();
            // CustomerService = ServiceLocator.Resolve<ICustomerService>();
            // ProductService = ServiceLocator.Resolve<IProductService>();

            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }

        private void LoadDashboard()
        {
            // TODO: Uncomment when services are wired up
            // lblCustomerCount.Text = CustomerService.GetTotalCount().ToString();
            // lblProductCount.Text = ProductService.GetTotalCount().ToString();
            // lblPendingOrderCount.Text = OrderService.GetPendingOrderCount().ToString();
            // lblTodayRevenue.Text = OrderService.GetTodayRevenue().ToString("C");
            // gvRecentOrders.DataSource = OrderService.GetRecentOrders(10);
            // gvRecentOrders.DataBind();
        }
    }
}
