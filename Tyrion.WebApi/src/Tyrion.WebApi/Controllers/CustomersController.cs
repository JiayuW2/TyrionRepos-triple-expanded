using System;
using System.Web.Http;
using Tyrion.Customers.Business.Interfaces;
using Tyrion.WebApi.Models;

namespace Tyrion.WebApi.Controllers
{
    [RoutePrefix("api/customers")]
    public class CustomersController : ApiController
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET api/customers
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var customers = _customerService.GetAll();
                return Ok(ApiResponse<object>.SuccessResponse(customers));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET api/customers/{id}
        [HttpGet]
        [Route("{id:guid}")]
        public IHttpActionResult GetById(Guid id)
        {
            try
            {
                var customer = _customerService.GetById(id);
                if (customer == null)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse(customer));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET api/customers/search?query={query}
        [HttpGet]
        [Route("search")]
        public IHttpActionResult Search([FromUri] string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                    return BadRequest("Search query is required.");

                var results = _customerService.Search(query);
                return Ok(ApiResponse<object>.SuccessResponse(results));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/customers
        [HttpPost]
        [Route("")]
        public IHttpActionResult Register([FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var customer = _customerService.Register(request);
                return Ok(ApiResponse<object>.SuccessResponse(customer, "Customer registered successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // PUT api/customers/{id}
        [HttpPut]
        [Route("{id:guid}")]
        public IHttpActionResult Update(Guid id, [FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var customer = _customerService.Update(id, request);
                if (customer == null)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse(customer, "Customer updated successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE api/customers/{id}
        [HttpDelete]
        [Route("{id:guid}")]
        public IHttpActionResult Deactivate(Guid id)
        {
            try
            {
                var result = _customerService.Deactivate(id);
                if (!result)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse((object)null, "Customer deactivated successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
