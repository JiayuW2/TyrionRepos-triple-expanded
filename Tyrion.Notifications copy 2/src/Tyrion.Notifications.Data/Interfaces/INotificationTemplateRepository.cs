using System.Collections.Generic;
using Tyrion.Core.Data.Interfaces;
using Tyrion.Notifications.Data.Entities;

namespace Tyrion.Notifications.Data.Interfaces
{
    public interface INotificationTemplateRepository : IRepository<NotificationTemplate>
    {
        NotificationTemplate GetByName(string name);

        IEnumerable<NotificationTemplate> GetActiveTemplates();
    }
}
