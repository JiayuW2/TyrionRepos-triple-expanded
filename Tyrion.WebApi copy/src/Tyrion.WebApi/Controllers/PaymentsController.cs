using System;
using System.Web.Http;
using Tyrion.Payments.Business.Interfaces;
using Tyrion.WebApi.Models;

namespace Tyrion.WebApi.Controllers
{
    [RoutePrefix("api/payments")]
    public class PaymentsController : ApiController
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // GET api/payments/order/{orderId}
        [HttpGet]
        [Route("order/{orderId:guid}")]
        public IHttpActionResult GetByOrder(Guid orderId)
        {
            try
            {
                var payments = _paymentService.GetByOrder(orderId);
                return Ok(ApiResponse<object>.SuccessResponse(payments));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET api/payments/{id}/status
        [HttpGet]
        [Route("{id:guid}/status")]
        public IHttpActionResult GetStatus(Guid id)
        {
            try
            {
                var status = _paymentService.GetStatus(id);
                if (status == null)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse(status));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/payments/authorize
        [HttpPost]
        [Route("authorize")]
        public IHttpActionResult Authorize([FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var result = _paymentService.Authorize(request);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Payment authorized successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/payments/capture
        [HttpPost]
        [Route("capture")]
        public IHttpActionResult Capture([FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var result = _paymentService.Capture(request);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Payment captured successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/payments/refund
        [HttpPost]
        [Route("refund")]
        public IHttpActionResult Refund([FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var result = _paymentService.Refund(request);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Payment refunded successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
