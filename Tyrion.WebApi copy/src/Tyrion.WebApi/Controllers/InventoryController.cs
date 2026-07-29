using System;
using System.Web.Http;
using Tyrion.Inventory.Business.Interfaces;
using Tyrion.WebApi.Models;

namespace Tyrion.WebApi.Controllers
{
    [RoutePrefix("api/inventory")]
    public class InventoryController : ApiController
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        // GET api/inventory/{productId}
        [HttpGet]
        [Route("{productId:guid}")]
        public IHttpActionResult CheckStock(Guid productId)
        {
            try
            {
                var stock = _inventoryService.CheckStock(productId);
                if (stock == null)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse(stock));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET api/inventory/low-stock?threshold={threshold}
        [HttpGet]
        [Route("low-stock")]
        public IHttpActionResult GetLowStock([FromUri] int threshold = 10)
        {
            try
            {
                var items = _inventoryService.GetLowStock(threshold);
                return Ok(ApiResponse<object>.SuccessResponse(items));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/inventory/reserve
        [HttpPost]
        [Route("reserve")]
        public IHttpActionResult Reserve([FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var result = _inventoryService.Reserve(request);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Inventory reserved successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/inventory/release
        [HttpPost]
        [Route("release")]
        public IHttpActionResult Release([FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var result = _inventoryService.Release(request);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Inventory released successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/inventory/adjust
        [HttpPost]
        [Route("adjust")]
        public IHttpActionResult Adjust([FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var result = _inventoryService.Adjust(request);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Inventory adjusted successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/inventory/transfer
        [HttpPost]
        [Route("transfer")]
        public IHttpActionResult Transfer([FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var result = _inventoryService.Transfer(request);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Inventory transferred successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
