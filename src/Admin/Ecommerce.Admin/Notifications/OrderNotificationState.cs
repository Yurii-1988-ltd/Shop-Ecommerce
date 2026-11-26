
namespace Ecommerce.Admin.Notifications;

public sealed record OrderNotificationItem(
    OrderCreatedAlertDto Notification,
    bool IsRead);

public sealed class OrderNotificationState
{
    private readonly object _lock = new();

    private readonly HashSet<Guid> _seenOrderIds = [];
    private readonly List<OrderNotificationItem> _items = [];

    public event Action? OnChange;

    public IReadOnlyList<OrderNotificationItem> Items
    {
        get
        {
            lock (_lock)
            {
                return _items.ToArray();
            }
        }
    }

    public int UnreadCount
    {
        get
        {
            lock (_lock)
            {
                return _items.Count(x => !x.IsRead);
            }
        }
    }

    public bool TryAdd(OrderCreatedAlertDto notification)
    {
        lock (_lock)
        {
            if (!_seenOrderIds.Add(notification.OrderId))
                return false;

            _items.Insert(
                0,
                new OrderNotificationItem(notification, IsRead: false));

            if (_items.Count > 50)
            {
                var removed = _items[^1];

                _items.RemoveAt(_items.Count - 1);
                _seenOrderIds.Remove(removed.Notification.OrderId);
            }
        }

        OnChange?.Invoke();
        return true;
    }

    public void MarkAsRead(Guid orderId)
    {
        var changed = false;

        lock (_lock)
        {
            var index = _items.FindIndex(
                x => x.Notification.OrderId == orderId);

            if (index < 0 || _items[index].IsRead)
                return;

            _items[index] = _items[index] with { IsRead = true };
            changed = true;
        }

        if (changed)
            OnChange?.Invoke();
    }

    public void MarkAllAsRead()
    {
        var changed = false;

        lock (_lock)
        {
            for (var i = 0; i < _items.Count; i++)
            {
                if (_items[i].IsRead)
                    continue;

                _items[i] = _items[i] with { IsRead = true };
                changed = true;
            }
        }

        if (changed)
            OnChange?.Invoke();
    }
}
