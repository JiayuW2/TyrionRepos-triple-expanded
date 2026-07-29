using System.Collections.Generic;
using Tyrion.Notifications.Data.Entities;

namespace Tyrion.Notifications.Business.Interfaces
{
    public interface INotificationPreferenceService
    {
        IEnumerable<NotificationPreference> GetPreferences(int customerId);

        void UpdatePreference(int customerId, string notificationType, string channel, bool isEnabled);

        bool IsChannelEnabled(int customerId, string notificationType, string channel);
    }
}
