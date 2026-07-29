using System.Collections.Generic;
using Tyrion.Notifications.Business.Models;
using Tyrion.Notifications.Data.Entities;

namespace Tyrion.Notifications.Business.Interfaces
{
    public interface INotificationService
    {
        Notification SendNotification(SendNotificationModel model);

        IEnumerable<Notification> SendBulkNotification(BulkNotificationModel model);

        void MarkAsRead(int notificationId);

        IEnumerable<Notification> GetCustomerNotifications(int customerId);

        int GetUnreadCount(int customerId);

        void RetryFailed();
    }
}
