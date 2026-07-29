using System.Collections.Generic;

namespace Tyrion.Notifications.Business.Models
{
    public class BulkNotificationModel
    {
        public List<int> CustomerIds { get; set; }

        public string TemplateName { get; set; }

        public string Channel { get; set; }

        public Dictionary<string, string> Parameters { get; set; }
    }
}
