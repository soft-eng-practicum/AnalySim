using System;
using System.Collections.Generic;

namespace Core.Models
{
    public class NotificationPage
    {
        public IReadOnlyList<NotificationListItem> Result { get; set; }
        public int Total { get; set; }
    }

    public class NotificationListItem
    {
        public int NotificationID { get; set; }
        public string Type { get; set; }
        public int? ActorUserID { get; set; }
        public int? ProjectID { get; set; }
        public int? CommentID { get; set; }
        public int? ProjectLogID { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string Link { get; set; }
        public string DataJson { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
