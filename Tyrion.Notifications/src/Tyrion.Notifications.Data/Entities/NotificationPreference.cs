using Tyrion.Core.Data.Entities;

namespace Tyrion.Notifications.Data.Entities
{
    public class NotificationPreference : BaseEntity
    {
        public int CustomerId { get; set; }

        public string NotificationType { get; set; }

        public string Channel { get; set; }

        public bool IsEnabled { get; set; }
    }
}
