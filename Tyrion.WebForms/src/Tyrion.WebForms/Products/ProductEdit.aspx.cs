using System;
using System.Web.UI;
using Tyrion.Products.Business;

namespace Tyrion.WebForms.Products
{
    public partial class ProductEdit : Page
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

                string idParam = Request.QueryString["id"];
                if (!string.IsNullOrEmpty(idParam) && int.TryParse(idParam, out int productId))
                {
                    LoadProduct(productId);
                }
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
            // ddlCategory.Items.Insert(0, new ListItem("-- Select Category --", ""));
        }

        private void LoadProduct(int productId)
        {
            // TODO: Uncomment when services are wired up
            // var product = ProductService.GetById(productId);
            // if (product != null)
            // {
            //     hfProductId.Value = product.ProductId.ToString();
            //     txtName.Text = product.Name;
            //     txtSku.Text = product.Sku;
            //     ddlCategory.SelectedValue = product.CategoryId.ToString();
            //     txtPrice.Text = product.Price.ToString("F2");
            //     txtStockQuantity.Text = product.StockQuantity.ToString();
            //     txtDescription.Text = product.Description;
            //     chkIsActive.Checked = product.IsActive;
            //     lblPageTitle.Text = "Edit Product";
            // }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            // TODO: Uncomment when services are wired up
            // int productId = int.Parse(hfProductId.Value);
            // if (productId == 0)
            // {
            //     var product = new Product
            //     {
            //         Name = txtName.Text.Trim(),
            //         Sku = txtSku.Text.Trim(),
            //         CategoryId = int.Parse(ddlCategory.SelectedValue),
            //         Price = decimal.Parse(txtPrice.Text),
            //         StockQuantity = int.Parse(txtStockQuantity.Text ?? "0"),
            //         Description = txtDescription.Text.Trim(),
            //         IsActive = chkIsActive.Checked
            //     };
            //     ProductService.Create(product);
            //     lblMessage.Text = "Product created successfully.";
            // }
            // else
            // {
            //     var product = ProductService.GetById(productId);
            //     product.Name = txtName.Text.Trim();
            //     product.Sku = txtSku.Text.Trim();
            //     product.CategoryId = int.Parse(ddlCategory.SelectedValue);
            //     product.Price = decimal.Parse(txtPrice.Text);
            //     product.StockQuantity = int.Parse(txtStockQuantity.Text ?? "0");
            //     product.Description = txtDescription.Text.Trim();
            //     product.IsActive = chkIsActive.Checked;
            //     ProductService.Update(product);
            //     lblMessage.Text = "Product updated successfully.";
            // }
            // lblMessage.Visible = true;
        }
    }
}
