using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Tyrion.Products.Business;

namespace Tyrion.WebForms.Products
{
    public partial class ProductList : Page
    {
        // TODO: Wire up DI container for proper dependency injection
        private IProductService ProductService { get; set; }
        private ICategoryService CategoryService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO: Replace with DI container resolution
            // ProductService = ServiceLocator.Resolve<IProductService>();
            // CategoryService = ServiceLocator.Resolve<ICategoryService>();

            if (!IsPostBack)
            {
                LoadCategories();
                BindGrid();
            }
        }

        private void LoadCategories()
        {
            // TODO: Uncomment when services are wired up
            // var categories = CategoryService.GetAll();
            // ddlCategory.DataSource = categories;
            // ddlCategory.DataTextField = "Name";
            // ddlCategory.DataValueField = "CategoryId";
            // ddlCategory.DataBind();
            // ddlCategory.Items.Insert(0, new ListItem("-- All Categories --", ""));
        }

        private void BindGrid()
        {
            // TODO: Uncomment when services are wired up
            // string categoryFilter = ddlCategory.SelectedValue;
            // var products = string.IsNullOrEmpty(categoryFilter)
            //     ? ProductService.GetAll()
            //     : ProductService.GetByCategory(int.Parse(categoryFilter));
            // gvProducts.DataSource = products;
            // gvProducts.DataBind();
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void gvProducts_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvProducts.PageIndex = e.NewPageIndex;
            BindGrid();
        }
    }
}
