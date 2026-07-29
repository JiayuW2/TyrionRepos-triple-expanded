using System;
using System.Web.Http;
using Tyrion.Shipping.Business.Interfaces;
using Tyrion.WebApi.Models;

namespace Tyrion.WebApi.Controllers
{
    [RoutePrefix("api/shipping")]
    public class ShippingController : ApiController
    {
        private readonly IShipmentService _shipmentService;

        public ShippingController(IShipmentService shipmentService)
        {
            _shipmentService = shipmentService;
        }

        // GET api/shipping/order/{orderId}
        [HttpGet]
        [Route("order/{orderId:guid}")]
        public IHttpActionResult GetByOrder(Guid orderId)
        {
            try
            {
                var shipments = _shipmentService.GetByOrder(orderId);
                return Ok(ApiResponse<object>.SuccessResponse(shipments));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET api/shipping/tracking/{trackingNumber}
        [HttpGet]
        [Route("tracking/{trackingNumber}")]
        public IHttpActionResult GetByTrackingNumber(string trackingNumber)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(trackingNumber))
                    return BadRequest("Tracking number is required.");

                var shipment = _shipmentService.GetByTrackingNumber(trackingNumber);
                if (shipment == null)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse(shipment));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/shipping
        [HttpPost]
        [Route("")]
        public IHttpActionResult CreateShipment([FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var shipment = _shipmentService.CreateShipment(request);
                return Ok(ApiResponse<object>.SuccessResponse(shipment, "Shipment created successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/shipping/{id}/tracking
        [HttpPost]
        [Route("{id:guid}/tracking")]
        public IHttpActionResult UpdateTracking(Guid id, [FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var shipment = _shipmentService.UpdateTracking(id, request);
                if (shipment == null)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse(shipment, "Tracking updated successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/shipping/{id}/delivered
        [HttpPost]
        [Route("{id:guid}/delivered")]
        public IHttpActionResult MarkDelivered(Guid id)
        {
            try
            {
                var shipment = _shipmentService.MarkDelivered(id);
                if (shipment == null)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse(shipment, "Shipment marked as delivered."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
