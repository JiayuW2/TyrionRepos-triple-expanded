using System.Linq;
using System.Web.Mvc;
using Tyrion.Products.Business;
using Tyrion.Mvc.ViewModels;

namespace Tyrion.Mvc.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductsController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public ActionResult Index(string search = null)
        {
            var products = _productService.Search(search)
                .Select(p => new ProductViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Sku = p.Sku,
                    Price = p.Price,
                    CategoryName = p.CategoryName,
                    IsActive = p.IsActive,
                    StockLevel = p.StockLevel
                }).ToList();

            ViewBag.Search = search;
            return View(products);
        }

        public ActionResult Details(int id)
        {
            var product = _productService.GetById(id);
            if (product == null)
                return HttpNotFound();

            var model = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Sku = product.Sku,
                Price = product.Price,
                CategoryName = product.CategoryName,
                IsActive = product.IsActive,
                StockLevel = product.StockLevel
            };

            return View(model);
        }

        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.Categories = new SelectList(_categoryService.GetAll(), "Id", "Name");
            return View(new ProductViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductViewModel model, int categoryId)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_categoryService.GetAll(), "Id", "Name");
                return View(model);
            }

            _productService.Create(model.Name, model.Sku, model.Price, categoryId);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var product = _productService.GetById(id);
            if (product == null)
                return HttpNotFound();

            var model = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Sku = product.Sku,
                Price = product.Price,
                CategoryName = product.CategoryName,
                IsActive = product.IsActive,
                StockLevel = product.StockLevel
            };

            ViewBag.Categories = new SelectList(_categoryService.GetAll(), "Id", "Name");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductViewModel model, int categoryId)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_categoryService.GetAll(), "Id", "Name");
                return View(model);
            }

            _productService.Update(model.Id, model.Name, model.Sku, model.Price, categoryId, model.IsActive);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var product = _productService.GetById(id);
            if (product == null)
                return HttpNotFound();

            var model = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Sku = product.Sku,
                Price = product.Price,
                CategoryName = product.CategoryName,
                IsActive = product.IsActive,
                StockLevel = product.StockLevel
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            _productService.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
