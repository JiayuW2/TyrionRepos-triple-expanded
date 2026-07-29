using System.Collections.Generic;
using Tyrion.Core.Data.Interfaces;
using Tyrion.Notifications.Data.Entities;

namespace Tyrion.Notifications.Data.Interfaces
{
    public interface INotificationRepository : IRepository<Notification>
    {
        IEnumerable<Notification> GetByCustomer(int customerId);

        IEnumerable<Notification> GetPending();

        IEnumerable<Notification> GetByStatus(string status);

        IEnumerable<Notification> GetUnread(int customerId);
    }
}
