using System;
using System.Web.Http;
using Tyrion.Orders.Business.Interfaces;
using Tyrion.WebApi.Models;

namespace Tyrion.WebApi.Controllers
{
    [RoutePrefix("api/orders")]
    public class OrdersController : ApiController
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET api/orders
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var orders = _orderService.GetAll();
                return Ok(ApiResponse<object>.SuccessResponse(orders));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET api/orders/{id}
        [HttpGet]
        [Route("{id:guid}")]
        public IHttpActionResult GetById(Guid id)
        {
            try
            {
                var order = _orderService.GetById(id);
                if (order == null)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse(order));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET api/orders/customer/{customerId}
        [HttpGet]
        [Route("customer/{customerId:guid}")]
        public IHttpActionResult GetByCustomer(Guid customerId)
        {
            try
            {
                var orders = _orderService.GetByCustomer(customerId);
                return Ok(ApiResponse<object>.SuccessResponse(orders));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET api/orders/number/{orderNumber}
        [HttpGet]
        [Route("number/{orderNumber}")]
        public IHttpActionResult GetByOrderNumber(string orderNumber)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(orderNumber))
                    return BadRequest("Order number is required.");

                var order = _orderService.GetByOrderNumber(orderNumber);
                if (order == null)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse(order));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/orders
        [HttpPost]
        [Route("")]
        public IHttpActionResult PlaceOrder([FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var order = _orderService.PlaceOrder(request);
                return Ok(ApiResponse<object>.SuccessResponse(order, "Order placed successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // PUT api/orders/{id}/status
        [HttpPut]
        [Route("{id:guid}/status")]
        public IHttpActionResult UpdateStatus(Guid id, [FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var order = _orderService.UpdateStatus(id, request);
                if (order == null)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse(order, "Order status updated successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE api/orders/{id}
        [HttpDelete]
        [Route("{id:guid}")]
        public IHttpActionResult Cancel(Guid id)
        {
            try
            {
                var result = _orderService.Cancel(id);
                if (!result)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse((object)null, "Order cancelled successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
