using System.Threading.Tasks;
using Core.Models;

namespace Core.Interfaces
{
    public interface INotificationRepository
    {
        Task<NotificationPage> GetNotificationsAsync(
            int recipientUserId,
            bool isAdmin,
            bool unreadOnly,
            int page,
            int pageSize);

        Task<int> GetUnreadCountAsync(int recipientUserId, bool isAdmin);
    }
}
