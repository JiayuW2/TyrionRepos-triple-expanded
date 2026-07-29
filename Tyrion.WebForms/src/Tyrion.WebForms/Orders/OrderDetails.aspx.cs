using System;
using System.Web.UI;
using Tyrion.Orders.Business;
using Tyrion.Shipping.Business;

namespace Tyrion.WebForms.Orders
{
    public partial class OrderDetails : Page
    {
        // TODO: Wire up DI container for proper dependency injection
        private IOrderService OrderService { get; set; }
        private IShippingService ShippingService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO: Replace with DI container resolution
            // OrderService = ServiceLocator.Resolve<IOrderService>();
            // ShippingService = ServiceLocator.Resolve<IShippingService>();

            if (!IsPostBack)
            {
                string idParam = Request.QueryString["id"];
                if (!string.IsNullOrEmpty(idParam) && int.TryParse(idParam, out int orderId))
                {
                    LoadOrder(orderId);
                }
                else
                {
                    Response.Redirect("~/Orders/OrderList");
                }
            }
        }

        private void LoadOrder(int orderId)
        {
            // TODO: Uncomment when services are wired up
            // var order = OrderService.GetById(orderId);
            // if (order == null)
            // {
            //     Response.Redirect("~/Orders/OrderList");
            //     return;
            // }
            //
            // lblOrderId.Text = order.OrderId.ToString();
            // lblCustomerName.Text = order.CustomerName;
            // lblOrderDate.Text = order.OrderDate.ToString("MM/dd/yyyy HH:mm");
            // lblStatus.Text = order.Status;
            // lblSubtotal.Text = order.Subtotal.ToString("C");
            // lblShipping.Text = order.ShippingCost.ToString("C");
            // lblTax.Text = order.Tax.ToString("C");
            // lblTotal.Text = order.Total.ToString("C");
            // ddlNewStatus.SelectedValue = order.Status;
            //
            // gvOrderItems.DataSource = order.Items;
            // gvOrderItems.DataBind();
            //
            // var statusHistory = OrderService.GetStatusHistory(orderId);
            // gvStatusHistory.DataSource = statusHistory;
            // gvStatusHistory.DataBind();
        }

        protected void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            // TODO: Uncomment when services are wired up
            // string idParam = Request.QueryString["id"];
            // if (int.TryParse(idParam, out int orderId))
            // {
            //     string newStatus = ddlNewStatus.SelectedValue;
            //     OrderService.UpdateStatus(orderId, newStatus, User.Identity.Name);
            //
            //     if (newStatus == "Shipped")
            //     {
            //         ShippingService.InitiateShipment(orderId);
            //     }
            //
            //     lblStatusMessage.Text = "Status updated successfully.";
            //     lblStatusMessage.Visible = true;
            //     LoadOrder(orderId);
            // }
        }
    }
}
