using System.Linq;
using System.Threading.Tasks;
using Core.Entities;
using Core.Helper;
using Core.Interfaces;
using Core.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public NotificationRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<NotificationPage> GetNotificationsAsync(
            int recipientUserId,
            bool isAdmin,
            bool unreadOnly,
            int page,
            int pageSize)
        {
            var query = ApplyVisibleNotificationScope(
                    _dbContext.Notifications
                        .AsNoTracking()
                        .Where(n => n.RecipientUserID == recipientUserId),
                    recipientUserId,
                    isAdmin);

            if (unreadOnly)
                query = query.Where(n => !n.IsRead);

            var total = await query.CountAsync();
            var notifications = await query
                .OrderByDescending(n => n.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(n => new NotificationListItem
                {
                    NotificationID = n.NotificationID,
                    Type = n.Type,
                    ActorUserID = n.ActorUserID,
                    ProjectID = n.ProjectID,
                    CommentID = n.CommentID,
                    ProjectLogID = n.ProjectLogID,
                    Title = n.Title,
                    Body = n.Body,
                    Link = n.Link,
                    DataJson = n.DataJson,
                    IsRead = n.IsRead,
                    ReadAt = n.ReadAt,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync();

            return new NotificationPage { Result = notifications, Total = total };
        }

        public Task<int> GetUnreadCountAsync(int recipientUserId, bool isAdmin)
        {
            return ApplyVisibleNotificationScope(
                    _dbContext.Notifications
                        .AsNoTracking()
                        .Where(n => n.RecipientUserID == recipientUserId),
                    recipientUserId,
                    isAdmin)
                .CountAsync(n => !n.IsRead);
        }

        private static IQueryable<Notification> ApplyVisibleNotificationScope(
            IQueryable<Notification> notifications,
            int userId,
            bool isAdmin)
        {
            if (isAdmin) return notifications;

            return notifications.Where(n =>
                n.Type == NotificationTypes.ProjectInvitationReceived ||
                !n.ProjectID.HasValue ||
                (n.Project.Visibility != null && n.Project.Visibility.ToLower() == "public") ||
                n.Project.ProjectUsers.Any(pu =>
                    pu.UserID == userId &&
                    pu.UserRole != null &&
                    pu.UserRole.ToLower() != "follower"));
        }
    }
}
