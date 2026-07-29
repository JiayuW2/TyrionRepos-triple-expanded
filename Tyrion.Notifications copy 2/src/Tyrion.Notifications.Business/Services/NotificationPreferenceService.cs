using System.Collections.Generic;
using System.Linq;
using Tyrion.Notifications.Business.Interfaces;
using Tyrion.Notifications.Data.Entities;
using Tyrion.Notifications.Data.Interfaces;

namespace Tyrion.Notifications.Business.Services
{
    public class NotificationPreferenceService : INotificationPreferenceService
    {
        private readonly INotificationRepository _notificationRepository;

        public NotificationPreferenceService(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public IEnumerable<NotificationPreference> GetPreferences(int customerId)
        {
            // In a full implementation, this would use a dedicated preference repository
            return Enumerable.Empty<NotificationPreference>();
        }

        public void UpdatePreference(int customerId, string notificationType, string channel, bool isEnabled)
        {
            // In a full implementation, this would update the preference in the repository
        }

        public bool IsChannelEnabled(int customerId, string notificationType, string channel)
        {
            // Default to enabled if no preference is set
            return true;
        }
    }
}
