using System.Linq;
using System.Web.Mvc;
using Tyrion.Orders.Business;
using Tyrion.Mvc.ViewModels;

namespace Tyrion.Mvc.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public ActionResult Index(string status = null)
        {
            var orders = _orderService.GetAll(status)
                .Select(o => new OrderViewModel
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.CustomerName,
                    Status = o.Status,
                    Total = o.Total,
                    OrderDate = o.OrderDate,
                    ItemCount = o.ItemCount
                }).ToList();

            ViewBag.StatusFilter = status;
            return View(orders);
        }

        public ActionResult Details(int id)
        {
            var order = _orderService.GetById(id);
            if (order == null)
                return HttpNotFound();

            var model = new OrderViewModel
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                CustomerName = order.CustomerName,
                Status = order.Status,
                Total = order.Total,
                OrderDate = order.OrderDate,
                ItemCount = order.ItemCount
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int id, string status)
        {
            _orderService.UpdateStatus(id, status);
            return RedirectToAction("Details", new { id });
        }
    }
}
