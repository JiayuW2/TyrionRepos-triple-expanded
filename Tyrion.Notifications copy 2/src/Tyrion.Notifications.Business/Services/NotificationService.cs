using System;
using System.Collections.Generic;
using System.Linq;
using Tyrion.Notifications.Business.Interfaces;
using Tyrion.Notifications.Business.Models;
using Tyrion.Notifications.Data.Entities;
using Tyrion.Notifications.Data.Interfaces;

namespace Tyrion.Notifications.Business.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly INotificationTemplateRepository _templateRepository;
        private readonly INotificationPreferenceService _preferenceService;

        public NotificationService(
            INotificationRepository notificationRepository,
            INotificationTemplateRepository templateRepository,
            INotificationPreferenceService preferenceService)
        {
            _notificationRepository = notificationRepository;
            _templateRepository = templateRepository;
            _preferenceService = preferenceService;
        }

        public Notification SendNotification(SendNotificationModel model)
        {
            if (!_preferenceService.IsChannelEnabled(model.CustomerId, model.TemplateName, model.Channel))
            {
                return null;
            }

            var template = _templateRepository.GetByName(model.TemplateName);
            if (template == null)
            {
                throw new InvalidOperationException($"Template '{model.TemplateName}' not found.");
            }

            var body = ResolveTemplate(template.BodyTemplate, model.Parameters);
            var subject = ResolveTemplate(template.Subject, model.Parameters);

            var notification = new Notification
            {
                CustomerId = model.CustomerId,
                Type = model.Channel,
                Subject = subject,
                Body = body,
                Status = "Pending",
                SentDate = null,
                ReadDate = null,
                RetryCount = 0
            };

            _notificationRepository.Add(notification);

            try
            {
                // Simulate sending the notification
                notification.Status = "Sent";
                notification.SentDate = DateTime.UtcNow;
            }
            catch (Exception)
            {
                notification.Status = "Failed";
                notification.RetryCount++;
            }

            _notificationRepository.Update(notification);

            return notification;
        }

        public IEnumerable<Notification> SendBulkNotification(BulkNotificationModel model)
        {
            var results = new List<Notification>();

            foreach (var customerId in model.CustomerIds)
            {
                var sendModel = new SendNotificationModel
                {
                    CustomerId = customerId,
                    TemplateName = model.TemplateName,
                    Channel = model.Channel,
                    Parameters = model.Parameters
                };

                var notification = SendNotification(sendModel);
                if (notification != null)
                {
                    results.Add(notification);
                }
            }

            return results;
        }

        public void MarkAsRead(int notificationId)
        {
            var notification = _notificationRepository.GetById(notificationId);
            if (notification == null)
            {
                throw new InvalidOperationException($"Notification with ID {notificationId} not found.");
            }

            notification.Status = "Read";
            notification.ReadDate = DateTime.UtcNow;
            _notificationRepository.Update(notification);
        }

        public IEnumerable<Notification> GetCustomerNotifications(int customerId)
        {
            return _notificationRepository.GetByCustomer(customerId);
        }

        public int GetUnreadCount(int customerId)
        {
            return _notificationRepository.GetUnread(customerId).Count();
        }

        public void RetryFailed()
        {
            var failedNotifications = _notificationRepository.GetByStatus("Failed");

            foreach (var notification in failedNotifications)
            {
                if (notification.RetryCount >= 3)
                {
                    continue;
                }

                try
                {
                    // Simulate retry sending
                    notification.Status = "Sent";
                    notification.SentDate = DateTime.UtcNow;
                }
                catch (Exception)
                {
                    notification.RetryCount++;
                }

                _notificationRepository.Update(notification);
            }
        }

        private string ResolveTemplate(string template, Dictionary<string, string> parameters)
        {
            if (string.IsNullOrEmpty(template) || parameters == null)
            {
                return template;
            }

            var result = template;
            foreach (var parameter in parameters)
            {
                result = result.Replace("{{" + parameter.Key + "}}", parameter.Value);
            }

            return result;
        }
    }
}
