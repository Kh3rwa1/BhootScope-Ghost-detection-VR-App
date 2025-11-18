using System;
using System.Collections.Generic;

namespace BhootScope.Utils
{
    /// <summary>
    /// Generic event bus for decoupled communication between game systems.
    /// Implements the publish-subscribe pattern for loose coupling.
    /// </summary>
    public static class EventBus
    {
        private static readonly Dictionary<Type, List<Delegate>> _handlers = new Dictionary<Type, List<Delegate>>();
        private static readonly object _lock = new object();

        /// <summary>
        /// Subscribes to an event type.
        /// </summary>
        /// <typeparam name="T">The event type</typeparam>
        /// <param name="handler">The handler to invoke when event is published</param>
        public static void Subscribe<T>(Action<T> handler) where T : IEvent
        {
            if (handler == null)
                throw new ArgumentNullException(nameof(handler));

            lock (_lock)
            {
                Type eventType = typeof(T);

                if (!_handlers.ContainsKey(eventType))
                {
                    _handlers[eventType] = new List<Delegate>();
                }

                _handlers[eventType].Add(handler);
                Logger.LogDebug($"EventBus: Subscribed to {eventType.Name}");
            }
        }

        /// <summary>
        /// Unsubscribes from an event type.
        /// </summary>
        /// <typeparam name="T">The event type</typeparam>
        /// <param name="handler">The handler to remove</param>
        public static void Unsubscribe<T>(Action<T> handler) where T : IEvent
        {
            if (handler == null)
                return;

            lock (_lock)
            {
                Type eventType = typeof(T);

                if (_handlers.TryGetValue(eventType, out List<Delegate> handlers))
                {
                    handlers.Remove(handler);
                    Logger.LogDebug($"EventBus: Unsubscribed from {eventType.Name}");
                }
            }
        }

        /// <summary>
        /// Publishes an event to all subscribers.
        /// </summary>
        /// <typeparam name="T">The event type</typeparam>
        /// <param name="eventData">The event data to publish</param>
        public static void Publish<T>(T eventData) where T : IEvent
        {
            List<Delegate> handlersCopy;

            lock (_lock)
            {
                Type eventType = typeof(T);

                if (!_handlers.TryGetValue(eventType, out List<Delegate> handlers))
                {
                    return;
                }

                // Create a copy to allow modifications during iteration
                handlersCopy = new List<Delegate>(handlers);
            }

            foreach (var handler in handlersCopy)
            {
                try
                {
                    ((Action<T>)handler)(eventData);
                }
                catch (Exception ex)
                {
                    Logger.LogError($"EventBus: Handler error for {typeof(T).Name}: {ex.Message}");
                }
            }

            Logger.LogDebug($"EventBus: Published {typeof(T).Name} to {handlersCopy.Count} handlers");
        }

        /// <summary>
        /// Clears all subscriptions.
        /// </summary>
        public static void Clear()
        {
            lock (_lock)
            {
                _handlers.Clear();
                Logger.LogInfo("EventBus: All subscriptions cleared");
            }
        }

        /// <summary>
        /// Clears subscriptions for a specific event type.
        /// </summary>
        public static void Clear<T>() where T : IEvent
        {
            lock (_lock)
            {
                _handlers.Remove(typeof(T));
                Logger.LogDebug($"EventBus: Subscriptions cleared for {typeof(T).Name}");
            }
        }

        /// <summary>
        /// Gets the number of subscribers for an event type.
        /// </summary>
        public static int GetSubscriberCount<T>() where T : IEvent
        {
            lock (_lock)
            {
                if (_handlers.TryGetValue(typeof(T), out List<Delegate> handlers))
                {
                    return handlers.Count;
                }
                return 0;
            }
        }
    }

    /// <summary>
    /// Marker interface for events.
    /// </summary>
    public interface IEvent { }

    #region Game Events

    /// <summary>
    /// Published when game state changes.
    /// </summary>
    public struct GameStateChangedEvent : IEvent
    {
        public Game.GameState PreviousState;
        public Game.GameState NewState;
    }

    /// <summary>
    /// Published when player sanity changes.
    /// </summary>
    public struct SanityChangedEvent : IEvent
    {
        public float PreviousSanity;
        public float NewSanity;
        public float SanityPercentage;
    }

    /// <summary>
    /// Published when evidence is collected.
    /// </summary>
    public struct EvidenceCollectedEvent : IEvent
    {
        public string EvidenceType;
        public int TotalEvidence;
        public int RequiredEvidence;
    }

    /// <summary>
    /// Published when ghost is detected.
    /// </summary>
    public struct GhostDetectedEvent : IEvent
    {
        public Ghost.GhostType GhostType;
        public UnityEngine.Vector3 Position;
        public float Distance;
        public string DetectorName;
    }

    /// <summary>
    /// Published when ghost starts hunting.
    /// </summary>
    public struct HuntStartedEvent : IEvent
    {
        public Ghost.GhostType GhostType;
        public float PlayerSanity;
    }

    /// <summary>
    /// Published when ghost stops hunting.
    /// </summary>
    public struct HuntEndedEvent : IEvent
    {
        public Ghost.GhostType GhostType;
        public float Duration;
    }

    /// <summary>
    /// Published when player is caught by ghost.
    /// </summary>
    public struct PlayerCaughtEvent : IEvent
    {
        public Ghost.GhostType GhostType;
        public UnityEngine.Vector3 Position;
    }

    /// <summary>
    /// Published when game ends.
    /// </summary>
    public struct GameEndedEvent : IEvent
    {
        public bool Victory;
        public string Reason;
        public float GameDuration;
        public int EvidenceCollected;
    }

    /// <summary>
    /// Published when player joins or leaves.
    /// </summary>
    public struct PlayerConnectionEvent : IEvent
    {
        public ulong PlayerId;
        public string PlayerName;
        public bool Connected;
    }

    /// <summary>
    /// Published when device battery changes.
    /// </summary>
    public struct DeviceBatteryEvent : IEvent
    {
        public string DeviceName;
        public float BatteryPercentage;
        public bool IsDepleted;
    }

    /// <summary>
    /// Published for audio events.
    /// </summary>
    public struct AudioEvent : IEvent
    {
        public string ClipName;
        public Audio.AudioCategory Category;
        public float Volume;
    }

    #endregion
}
