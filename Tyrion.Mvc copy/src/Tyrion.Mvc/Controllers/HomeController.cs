using System.Linq;
using System.Web.Mvc;
using Tyrion.Customers.Business;
using Tyrion.Products.Business;
using Tyrion.Orders.Business;
using Tyrion.Inventory.Business;
using Tyrion.Mvc.ViewModels;

namespace Tyrion.Mvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICustomerService _customerService;
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly IInventoryService _inventoryService;

        public HomeController(
            ICustomerService customerService,
            IProductService productService,
            IOrderService orderService,
            IInventoryService inventoryService)
        {
            _customerService = customerService;
            _productService = productService;
            _orderService = orderService;
            _inventoryService = inventoryService;
        }

        public ActionResult Index()
        {
            var model = new DashboardViewModel
            {
                TotalCustomers = _customerService.GetTotalCount(),
                TotalProducts = _productService.GetTotalCount(),
                TotalOrders = _orderService.GetTotalCount(),
                RecentOrders = _orderService.GetRecentOrders(5)
                    .Select(o => new OrderViewModel
                    {
                        Id = o.Id,
                        OrderNumber = o.OrderNumber,
                        CustomerName = o.CustomerName,
                        Status = o.Status,
                        Total = o.Total,
                        OrderDate = o.OrderDate,
                        ItemCount = o.ItemCount
                    }).ToList(),
                LowStockCount = _inventoryService.GetLowStockCount()
            };

            return View(model);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Tyrion E-Commerce Administration Platform";
            return View();
        }
    }
}
