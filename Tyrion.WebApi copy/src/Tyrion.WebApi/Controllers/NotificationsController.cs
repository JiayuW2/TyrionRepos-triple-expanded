using System;
using System.Web.Http;
using Tyrion.Notifications.Business.Interfaces;
using Tyrion.WebApi.Models;

namespace Tyrion.WebApi.Controllers
{
    [RoutePrefix("api/notifications")]
    public class NotificationsController : ApiController
    {
        private readonly INotificationService _notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        // GET api/notifications/customer/{customerId}
        [HttpGet]
        [Route("customer/{customerId:guid}")]
        public IHttpActionResult GetByCustomer(Guid customerId)
        {
            try
            {
                var notifications = _notificationService.GetByCustomer(customerId);
                return Ok(ApiResponse<object>.SuccessResponse(notifications));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET api/notifications/customer/{customerId}/unread-count
        [HttpGet]
        [Route("customer/{customerId:guid}/unread-count")]
        public IHttpActionResult GetUnreadCount(Guid customerId)
        {
            try
            {
                var count = _notificationService.GetUnreadCount(customerId);
                return Ok(ApiResponse<object>.SuccessResponse(count));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/notifications/send
        [HttpPost]
        [Route("send")]
        public IHttpActionResult Send([FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var result = _notificationService.Send(request);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Notification sent successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/notifications/send-bulk
        [HttpPost]
        [Route("send-bulk")]
        public IHttpActionResult SendBulk([FromBody] object request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required.");

                var result = _notificationService.SendBulk(request);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Bulk notifications sent successfully."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/notifications/{id}/mark-read
        [HttpPost]
        [Route("{id:guid}/mark-read")]
        public IHttpActionResult MarkRead(Guid id)
        {
            try
            {
                var result = _notificationService.MarkRead(id);
                if (!result)
                    return NotFound();

                return Ok(ApiResponse<object>.SuccessResponse((object)null, "Notification marked as read."));
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
