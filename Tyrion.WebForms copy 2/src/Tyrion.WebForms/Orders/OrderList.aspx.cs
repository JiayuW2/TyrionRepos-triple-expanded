using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Tyrion.Orders.Business;

namespace Tyrion.WebForms.Orders
{
    public partial class OrderList : Page
    {
        // TODO: Wire up DI container for proper dependency injection
        private IOrderService OrderService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO: Replace with DI container resolution
            // OrderService = ServiceLocator.Resolve<IOrderService>();

            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            // TODO: Uncomment when services are wired up
            // string status = ddlStatus.SelectedValue;
            // DateTime? fromDate = string.IsNullOrEmpty(txtFromDate.Text) ? (DateTime?)null : DateTime.Parse(txtFromDate.Text);
            // DateTime? toDate = string.IsNullOrEmpty(txtToDate.Text) ? (DateTime?)null : DateTime.Parse(txtToDate.Text);
            //
            // var orders = OrderService.Search(status, fromDate, toDate);
            // gvOrders.DataSource = orders;
            // gvOrders.DataBind();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            gvOrders.PageIndex = 0;
            BindGrid();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlStatus.SelectedIndex = 0;
            txtFromDate.Text = string.Empty;
            txtToDate.Text = string.Empty;
            gvOrders.PageIndex = 0;
            BindGrid();
        }

        protected void gvOrders_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvOrders.PageIndex = e.NewPageIndex;
            BindGrid();
        }
    }
}
