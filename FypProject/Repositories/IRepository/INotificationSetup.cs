using FypProject.Database.Tables;
using FypProject.Models;

namespace FypProject.Repositories.IRepository
{
    public interface INotificationSetup
    {
        ActionResponseList<NotificationDTO> GetNotifications();
        ActionResponse UpdateNotification(long notifyID, bool isRead);
        ActionResponse AddNotification(Notifications notify);
    }
}
