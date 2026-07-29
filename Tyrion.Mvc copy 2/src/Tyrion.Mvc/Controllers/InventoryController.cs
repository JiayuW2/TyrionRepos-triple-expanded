using System.Web.Mvc;
using Tyrion.Inventory.Business;

namespace Tyrion.Mvc.Controllers
{
    public class InventoryController : Controller
    {
        private readonly IInventoryService _inventoryService;
        private readonly IWarehouseService _warehouseService;

        public InventoryController(IInventoryService inventoryService, IWarehouseService warehouseService)
        {
            _inventoryService = inventoryService;
            _warehouseService = warehouseService;
        }

        public ActionResult Index()
        {
            var inventory = _inventoryService.GetAll();
            return View(inventory);
        }

        public ActionResult LowStock()
        {
            var lowStockItems = _inventoryService.GetLowStockItems();
            return View(lowStockItems);
        }

        [HttpGet]
        public ActionResult Adjust(int id)
        {
            var item = _inventoryService.GetById(id);
            if (item == null)
                return HttpNotFound();

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Adjust(int id, int quantity, string reason)
        {
            _inventoryService.AdjustStock(id, quantity, reason);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Transfer(int id)
        {
            var item = _inventoryService.GetById(id);
            if (item == null)
                return HttpNotFound();

            ViewBag.Warehouses = new SelectList(_warehouseService.GetAll(), "Id", "Name");
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Transfer(int id, int targetWarehouseId, int quantity)
        {
            _inventoryService.Transfer(id, targetWarehouseId, quantity);
            return RedirectToAction("Index");
        }
    }
}
