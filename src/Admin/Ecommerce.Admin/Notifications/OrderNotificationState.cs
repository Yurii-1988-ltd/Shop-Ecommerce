using Ecommerce.Admin.Notifications;

namespace Ecommerce.Admin.Notifications;

public sealed record OrderNotificationItem(
    OrderCreatedAlertDto Notification,
    bool IsRead);

public sealed class OrderNotificationState
{
    private readonly HashSet<Guid> _seenOrderIds = [];
    private readonly List<OrderNotificationItem> _items = [];

    public event Action? OnChange;

    public IReadOnlyList<OrderNotificationItem> Items => _items;

    public int UnreadCount => _items.Count(x => !x.IsRead);

    public bool TryAdd(OrderCreatedAlertDto notification)
    {
        if (!_seenOrderIds.Add(notification.OrderId))
            return false;

        _items.Insert(0, new OrderNotificationItem(notification, IsRead: false));

        if (_items.Count > 50)
        {
            var removed = _items[^1];
            _items.RemoveAt(_items.Count - 1);
            _seenOrderIds.Remove(removed.Notification.OrderId);
        }

        OnChange?.Invoke();
        return true;
    }

    public void MarkAsRead(Guid orderId)
    {
        var index = _items.FindIndex(x => x.Notification.OrderId == orderId);
        if (index < 0 || _items[index].IsRead)
            return;

        _items[index] = _items[index] with { IsRead = true };
        OnChange?.Invoke();
    }

    public void MarkAllAsRead()
    {
        var changed = false;
        for (var i = 0; i < _items.Count; i++)
        {
            if (!_items[i].IsRead)
            {
                _items[i] = _items[i] with { IsRead = true };
                changed = true;
            }
        }

        if (changed)
            OnChange?.Invoke();
    }
}