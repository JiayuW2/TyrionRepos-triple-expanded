using System;
using Tyrion.Core.Data.Entities;

namespace Tyrion.Notifications.Data.Entities
{
    public class Notification : BaseEntity
    {
        public int CustomerId { get; set; }

        public string Type { get; set; }

        public string Subject { get; set; }

        public string Body { get; set; }

        public string Status { get; set; }

        public DateTime? SentDate { get; set; }

        public DateTime? ReadDate { get; set; }

        public int RetryCount { get; set; }
    }
}
