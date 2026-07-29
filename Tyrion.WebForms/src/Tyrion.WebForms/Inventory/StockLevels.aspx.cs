using System;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;
using Tyrion.Inventory.Business;

namespace Tyrion.WebForms.Inventory
{
    public partial class StockLevels : Page
    {
        // TODO: Wire up DI container for proper dependency injection
        private IInventoryService InventoryService { get; set; }

        private const int LowStockThreshold = 10;

        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO: Replace with DI container resolution
            // InventoryService = ServiceLocator.Resolve<IInventoryService>();

            if (!IsPostBack)
            {
                LoadSummary();
                BindGrid();
            }
        }

        private void LoadSummary()
        {
            // TODO: Uncomment when services are wired up
            // var summary = InventoryService.GetStockSummary();
            // lblOutOfStock.Text = summary.OutOfStockCount.ToString();
            // lblLowStock.Text = summary.LowStockCount.ToString();
            // lblInStock.Text = summary.InStockCount.ToString();
            // lblTotalSkus.Text = summary.TotalSkuCount.ToString();
        }

        private void BindGrid()
        {
            // TODO: Uncomment when services are wired up
            // var stockLevels = chkShowLowOnly.Checked
            //     ? InventoryService.GetLowStockItems(LowStockThreshold)
            //     : InventoryService.GetAllStockLevels();
            // gvStockLevels.DataSource = stockLevels;
            // gvStockLevels.DataBind();
        }

        protected void gvStockLevels_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Highlight rows based on stock level
                // TODO: Uncomment when data binding is active
                // int quantityOnHand = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "QuantityOnHand"));
                // int reorderPoint = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "ReorderPoint"));
                //
                // if (quantityOnHand == 0)
                // {
                //     e.Row.CssClass = "out-of-stock";
                // }
                // else if (quantityOnHand <= reorderPoint)
                // {
                //     e.Row.CssClass = "low-stock";
                // }
            }
        }

        protected void chkShowLowOnly_CheckedChanged(object sender, EventArgs e)
        {
            gvStockLevels.PageIndex = 0;
            BindGrid();
        }

        protected void gvStockLevels_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvStockLevels.PageIndex = e.NewPageIndex;
            BindGrid();
        }
    }
}
