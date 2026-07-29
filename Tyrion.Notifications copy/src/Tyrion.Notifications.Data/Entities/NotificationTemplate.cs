using Tyrion.Core.Data.Entities;

namespace Tyrion.Notifications.Data.Entities
{
    public class NotificationTemplate : BaseEntity
    {
        public string Name { get; set; }

        public string Type { get; set; }

        public string Subject { get; set; }

        public string BodyTemplate { get; set; }

        public bool IsActive { get; set; }
    }
}
