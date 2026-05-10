using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public interface INotificationService
    {
        Task<IEnumerable<Notification>> GetUnreadAsync();
        Task<IEnumerable<Notification>> GetAllAsync();
        Task<bool> MarkAsReadAsync(int id);
        Task MarkAllAsReadAsync();
        Task<int> GetUnreadCountAsync();
        Task<QuickRestockResult> RestockFromNotificationAsync(int notificationId, QuickRestockDTO dto);
    }
}