using LPDF.Core.Events;
using System.Collections.Concurrent;

namespace LPDF.Events;

/// <summary>
/// Central event router for coordinating events between PDF components
/// </summary>
public class PDFEventRouter : IDisposable
{
    private readonly ConcurrentDictionary<Type, List<EventHandlerSubscription>> _subscriptions;
    private readonly ConcurrentDictionary<string, WeakReference> _componentReferences;
    private readonly SemaphoreSlim _lock;
    private bool _disposed;

    /// <summary>
    /// Event raised when an error occurs during event routing
    /// </summary>
    public event EventHandler<EventRoutingErrorEventArgs>? RoutingError;

    /// <summary>
    /// Gets the number of active subscriptions
    /// </summary>
    public int SubscriptionCount => _subscriptions.Values.Sum(list => list.Count);

    /// <summary>
    /// Initializes a new instance of the PDFEventRouter class
    /// </summary>
    public PDFEventRouter()
    {
        _subscriptions = new ConcurrentDictionary<Type, List<EventHandlerSubscription>>();
        _componentReferences = new ConcurrentDictionary<string, WeakReference>();
        _lock = new SemaphoreSlim(1, 1);
    }

    /// <summary>
    /// Subscribes to events of a specific type
    /// </summary>
    /// <typeparam name="TEventArgs">The event arguments type</typeparam>
    /// <param name="subscriberId">Unique identifier for the subscriber</param>
    /// <param name="handler">The event handler</param>
    /// <param name="priority">Handler priority (higher = earlier execution)</param>
    /// <param name="filter">Optional filter function</param>
    /// <returns>A subscription token that can be used to unsubscribe</returns>
    public IDisposable Subscribe<TEventArgs>(
        string subscriberId,
        EventHandler<TEventArgs> handler,
        int priority = 0,
        Func<TEventArgs, bool>? filter = null) where TEventArgs : EventArgs
    {
        if (string.IsNullOrEmpty(subscriberId))
            throw new ArgumentException("Subscriber ID cannot be null or empty", nameof(subscriberId));

        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        var subscription = new EventHandlerSubscription(
            subscriberId,
            new EventHandler<EventArgs>((s, e) => handler(s, (TEventArgs)e)),
            priority,
            filter != null ? (Func<EventArgs, bool>)(e => filter((TEventArgs)e)) : null);

        var eventType = typeof(TEventArgs);
        _subscriptions.AddOrUpdate(eventType,
            new List<EventHandlerSubscription> { subscription },
            (_, list) =>
            {
                lock (list)
                {
                    list.Add(subscription);
                    // Sort by priority (descending)
                    list.Sort((a, b) => b.Priority.CompareTo(a.Priority));
                }
                return list;
            });

        // Store component reference
        _componentReferences.TryAdd(subscriberId, new WeakReference(handler.Target));

        return new EventSubscriptionToken(() => Unsubscribe(subscription));
    }

    /// <summary>
    /// Unsubscribes a specific event handler
    /// </summary>
    /// <param name="subscription">The subscription to remove</param>
    public void Unsubscribe(EventHandlerSubscription subscription)
    {
        if (subscription == null)
            return;

        var eventType = subscription.EventType;
        if (_subscriptions.TryGetValue(eventType, out var handlers))
        {
            lock (handlers)
            {
                handlers.Remove(subscription);
            }
        }
    }

    /// <summary>
    /// Unsubscribes all handlers for a specific subscriber
    /// </summary>
    /// <param name="subscriberId">The subscriber identifier</param>
    public void UnsubscribeAll(string subscriberId)
    {
        if (string.IsNullOrEmpty(subscriberId))
            return;

        foreach (var kvp in _subscriptions)
        {
            lock (kvp.Value)
            {
                kvp.Value.RemoveAll(sub => sub.SubscriberId == subscriberId);
            }
        }

        _componentReferences.TryRemove(subscriberId, out _);
    }

    /// <summary>
    /// Publishes an event to all subscribers
    /// </summary>
    /// <typeparam name="TEventArgs">The event arguments type</typeparam>
    /// <param name="sender">The event sender</param>
    /// <param name="eventArgs">The event arguments</param>
    /// <param name="async">Whether to invoke handlers asynchronously</param>
    /// <returns>A task that completes when all handlers have been invoked</returns>
    public async Task PublishAsync<TEventArgs>(
        object? sender,
        TEventArgs eventArgs,
        bool async = true) where TEventArgs : EventArgs
    {
        if (_disposed)
            return;

        var eventType = typeof(TEventArgs);
        if (!_subscriptions.TryGetValue(eventType, out var handlers))
            return;

        List<EventHandlerSubscription> handlersToInvoke;
        lock (handlers)
        {
            // Clone the list to avoid modification during iteration
            handlersToInvoke = handlers.Where(h => ShouldInvokeHandler(h, eventArgs)).ToList();
        }

        if (async)
        {
            var tasks = handlersToInvoke.Select(handler =>
                InvokeHandlerSafeAsync(handler, sender, eventArgs));
            await Task.WhenAll(tasks);
        }
        else
        {
            foreach (var handler in handlersToInvoke)
            {
                await InvokeHandlerSafeAsync(handler, sender, eventArgs);
            }
        }

        // Clean up dead references
        CleanupDeadReferences();
    }

    /// <summary>
    /// Determines if a handler should be invoked based on filter and target availability
    /// </summary>
    private bool ShouldInvokeHandler(EventHandlerSubscription handler, EventArgs eventArgs)
    {
        // Check filter
        if (handler.Filter != null && !handler.Filter(eventArgs))
            return false;

        // Check if target is still alive
        if (handler.Target != null && _componentReferences.TryGetValue(handler.SubscriberId, out var weakRef))
        {
            return weakRef.IsAlive;
        }

        return true;
    }

    /// <summary>
    /// Invokes a handler safely with error handling
    /// </summary>
    private async Task InvokeHandlerSafeAsync(EventHandlerSubscription handler, object? sender, EventArgs eventArgs)
    {
        try
        {
            if (handler.IsAsync)
            {
                await handler.InvokeAsync(sender, eventArgs);
            }
            else
            {
                handler.Invoke(sender, eventArgs);
            }
        }
        catch (Exception ex)
        {
            OnRoutingError(new EventRoutingErrorEventArgs(
                handler.SubscriberId,
                handler.EventType,
                ex));
        }
    }

    /// <summary>
    /// Cleans up handlers whose target objects have been garbage collected
    /// </summary>
    private void CleanupDeadReferences()
    {
        foreach (var kvp in _subscriptions)
        {
            lock (kvp.Value)
            {
                kvp.Value.RemoveAll(handler =>
                {
                    if (handler.Target != null && _componentReferences.TryGetValue(handler.SubscriberId, out var weakRef))
                    {
                        return !weakRef.IsAlive;
                    }
                    return false;
                });
            }
        }

        // Remove dead component references
        foreach (var kvp in _componentReferences)
        {
            if (!kvp.Value.IsAlive)
            {
                _componentReferences.TryRemove(kvp.Key, out _);
            }
        }
    }

    /// <summary>
    /// Raises the RoutingError event
    /// </summary>
    protected virtual void OnRoutingError(EventRoutingErrorEventArgs e)
    {
        RoutingError?.Invoke(this, e);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed)
            return;

        _subscriptions.Clear();
        _componentReferences.Clear();
        _lock.Dispose();
        _disposed = true;

        GC.SuppressFinalize(this);
    }
}

/// <summary>
/// Represents a subscription to an event
/// </summary>
public class EventHandlerSubscription
{
    /// <summary>
    /// Gets the subscriber identifier
    /// </summary>
    public string SubscriberId { get; }

    /// <summary>
    /// Gets the event type
    /// </summary>
    public Type EventType { get; }

    /// <summary>
    /// Gets the handler priority (higher = earlier execution)
    /// </summary>
    public int Priority { get; }

    /// <summary>
    /// Gets the filter function
    /// </summary>
    public Func<EventArgs, bool>? Filter { get; }

    /// <summary>
    /// Gets the target object (weak reference)
    /// </summary>
    public object? Target { get; }

    /// <summary>
    /// Gets whether this handler is async
    /// </summary>
    public bool IsAsync { get; }

    private readonly Delegate _handler;

    /// <summary>
    /// Initializes a new instance of the EventHandlerSubscription class
    /// </summary>
    public EventHandlerSubscription(
        string subscriberId,
        Delegate handler,
        int priority,
        Func<EventArgs, bool>? filter)
    {
        SubscriberId = subscriberId;
        _handler = handler;
        Priority = priority;
        Filter = filter;
        EventType = GetEventHandlerType(handler);
        Target = handler.Target;
        IsAsync = IsAsyncHandler(handler);
    }

    /// <summary>
    /// Invokes the event handler
    /// </summary>
    public void Invoke(object? sender, EventArgs eventArgs)
    {
        _handler.DynamicInvoke(sender, eventArgs);
    }

    /// <summary>
    /// Invokes the event handler asynchronously
    /// </summary>
    public Task InvokeAsync(object? sender, EventArgs eventArgs)
    {
        var result = _handler.DynamicInvoke(sender, eventArgs);
        return result as Task ?? Task.CompletedTask;
    }

    private Type GetEventHandlerType(Delegate handler)
    {
        var invokeMethod = handler.Method;
        var parameters = invokeMethod.GetParameters();
        if (parameters.Length >= 2)
        {
            return parameters[1].ParameterType;
        }
        return typeof(EventArgs);
    }

    private bool IsAsyncHandler(Delegate handler)
    {
        return handler.Method.ReturnType == typeof(Task);
    }
}

/// <summary>
/// Token for managing event subscriptions
/// </summary>
public class EventSubscriptionToken : IDisposable
{
    private readonly Action _unsubscribeAction;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the EventSubscriptionToken class
    /// </summary>
    /// <param name="unsubscribeAction">Action to execute when unsubscribing</param>
    public EventSubscriptionToken(Action unsubscribeAction)
    {
        _unsubscribeAction = unsubscribeAction ?? throw new ArgumentNullException(nameof(unsubscribeAction));
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed)
            return;

        _unsubscribeAction();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}

/// <summary>
/// Event arguments for routing errors
/// </summary>
public class EventRoutingErrorEventArgs : EventArgs
{
    /// <summary>
    /// Gets the subscriber that caused the error
    /// </summary>
    public string SubscriberId { get; }

    /// <summary>
    /// Gets the event type that failed to route
    /// </summary>
    public Type EventType { get; }

    /// <summary>
    /// Gets the exception that occurred
    /// </summary>
    public Exception Exception { get; }

    /// <summary>
    /// Initializes a new instance of the EventRoutingErrorEventArgs class
    /// </summary>
    public EventRoutingErrorEventArgs(string subscriberId, Type eventType, Exception exception)
    {
        SubscriberId = subscriberId;
        EventType = eventType;
        Exception = exception;
    }
}
