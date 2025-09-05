namespace WebShop.EventBus;

public class EventBus: IEventBus
{
    private readonly Dictionary<string, List<Action<object?>>> _handlers = new();

    public void Subscribe(string eventName, Action<object?> handler)
    {
        if (!_handlers.ContainsKey(eventName))
            _handlers[eventName] = new List<Action<object?>>();
        
        _handlers[eventName].Add(handler);
    }

    public void Publish(string eventName, object? payload = null)
    {
        if (_handlers.TryGetValue(eventName, out var handlers))
        {
            foreach (var handler in handlers)
                handler(payload);
        }
    }   
}