using System.Linq;
using System.Web.Mvc;
using Tyrion.Customers.Business;
using Tyrion.Mvc.ViewModels;

namespace Tyrion.Mvc.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public ActionResult Index()
        {
            var customers = _customerService.GetAll()
                .Select(c => new CustomerViewModel
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    Email = c.Email,
                    Phone = c.Phone,
                    IsActive = c.IsActive,
                    AddressCount = c.AddressCount
                }).ToList();

            return View(customers);
        }

        public ActionResult Details(int id)
        {
            var customer = _customerService.GetById(id);
            if (customer == null)
                return HttpNotFound();

            var model = new CustomerViewModel
            {
                Id = customer.Id,
                FullName = customer.FullName,
                Email = customer.Email,
                Phone = customer.Phone,
                IsActive = customer.IsActive,
                AddressCount = customer.AddressCount
            };

            return View(model);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View(new CustomerViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CustomerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _customerService.Create(model.FullName, model.Email, model.Phone);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var customer = _customerService.GetById(id);
            if (customer == null)
                return HttpNotFound();

            var model = new CustomerViewModel
            {
                Id = customer.Id,
                FullName = customer.FullName,
                Email = customer.Email,
                Phone = customer.Phone,
                IsActive = customer.IsActive,
                AddressCount = customer.AddressCount
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CustomerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _customerService.Update(model.Id, model.FullName, model.Email, model.Phone, model.IsActive);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var customer = _customerService.GetById(id);
            if (customer == null)
                return HttpNotFound();

            var model = new CustomerViewModel
            {
                Id = customer.Id,
                FullName = customer.FullName,
                Email = customer.Email,
                Phone = customer.Phone,
                IsActive = customer.IsActive,
                AddressCount = customer.AddressCount
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            _customerService.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
