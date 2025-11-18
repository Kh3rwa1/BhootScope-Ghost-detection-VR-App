using System;
using System.Collections.Generic;
using UnityEngine;

namespace BhootScope.Utils
{
    /// <summary>
    /// Service locator pattern implementation for dependency injection.
    /// Provides a centralized registry for game services and promotes loose coupling.
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> _services = new Dictionary<Type, object>();
        private static readonly Dictionary<Type, Func<object>> _factories = new Dictionary<Type, Func<object>>();
        private static readonly object _lock = new object();

        /// <summary>
        /// Registers a service instance with the service locator.
        /// </summary>
        /// <typeparam name="T">The service interface type</typeparam>
        /// <param name="service">The service instance</param>
        /// <exception cref="ArgumentNullException">Thrown when service is null</exception>
        public static void Register<T>(T service) where T : class
        {
            if (service == null)
                throw new ArgumentNullException(nameof(service), "Cannot register null service");

            lock (_lock)
            {
                Type type = typeof(T);

                if (_services.ContainsKey(type))
                {
                    Logger.LogWarning($"ServiceLocator: Overwriting existing service of type {type.Name}");
                }

                _services[type] = service;
                Logger.LogDebug($"ServiceLocator: Registered service {type.Name}");
            }
        }

        /// <summary>
        /// Registers a factory function for lazy instantiation of a service.
        /// </summary>
        /// <typeparam name="T">The service interface type</typeparam>
        /// <param name="factory">The factory function to create the service</param>
        public static void RegisterFactory<T>(Func<T> factory) where T : class
        {
            if (factory == null)
                throw new ArgumentNullException(nameof(factory), "Cannot register null factory");

            lock (_lock)
            {
                Type type = typeof(T);
                _factories[type] = () => factory();
                Logger.LogDebug($"ServiceLocator: Registered factory for {type.Name}");
            }
        }

        /// <summary>
        /// Gets a service from the service locator.
        /// </summary>
        /// <typeparam name="T">The service interface type</typeparam>
        /// <returns>The service instance</returns>
        /// <exception cref="InvalidOperationException">Thrown when service is not registered</exception>
        public static T Get<T>() where T : class
        {
            lock (_lock)
            {
                Type type = typeof(T);

                // Check for registered instance
                if (_services.TryGetValue(type, out object service))
                {
                    return (T)service;
                }

                // Check for factory
                if (_factories.TryGetValue(type, out Func<object> factory))
                {
                    T instance = (T)factory();
                    _services[type] = instance;
                    _factories.Remove(type);
                    Logger.LogDebug($"ServiceLocator: Created service {type.Name} from factory");
                    return instance;
                }

                throw new InvalidOperationException($"Service of type {type.Name} is not registered");
            }
        }

        /// <summary>
        /// Tries to get a service from the service locator.
        /// </summary>
        /// <typeparam name="T">The service interface type</typeparam>
        /// <param name="service">The service instance if found</param>
        /// <returns>True if service was found, false otherwise</returns>
        public static bool TryGet<T>(out T service) where T : class
        {
            lock (_lock)
            {
                Type type = typeof(T);

                if (_services.TryGetValue(type, out object obj))
                {
                    service = (T)obj;
                    return true;
                }

                if (_factories.TryGetValue(type, out Func<object> factory))
                {
                    service = (T)factory();
                    _services[type] = service;
                    _factories.Remove(type);
                    return true;
                }

                service = null;
                return false;
            }
        }

        /// <summary>
        /// Checks if a service is registered.
        /// </summary>
        /// <typeparam name="T">The service interface type</typeparam>
        /// <returns>True if service is registered</returns>
        public static bool IsRegistered<T>() where T : class
        {
            lock (_lock)
            {
                Type type = typeof(T);
                return _services.ContainsKey(type) || _factories.ContainsKey(type);
            }
        }

        /// <summary>
        /// Unregisters a service from the service locator.
        /// </summary>
        /// <typeparam name="T">The service interface type</typeparam>
        public static void Unregister<T>() where T : class
        {
            lock (_lock)
            {
                Type type = typeof(T);
                _services.Remove(type);
                _factories.Remove(type);
                Logger.LogDebug($"ServiceLocator: Unregistered service {type.Name}");
            }
        }

        /// <summary>
        /// Clears all registered services.
        /// </summary>
        public static void Clear()
        {
            lock (_lock)
            {
                _services.Clear();
                _factories.Clear();
                Logger.LogInfo("ServiceLocator: All services cleared");
            }
        }

        /// <summary>
        /// Gets all registered service types.
        /// </summary>
        /// <returns>Array of registered service types</returns>
        public static Type[] GetRegisteredTypes()
        {
            lock (_lock)
            {
                var types = new List<Type>();
                types.AddRange(_services.Keys);
                types.AddRange(_factories.Keys);
                return types.ToArray();
            }
        }
    }

    /// <summary>
    /// Interface for services that require initialization.
    /// </summary>
    public interface IInitializable
    {
        /// <summary>
        /// Initializes the service.
        /// </summary>
        void Initialize();
    }

    /// <summary>
    /// Interface for services that require cleanup.
    /// </summary>
    public interface IDisposableService
    {
        /// <summary>
        /// Disposes of service resources.
        /// </summary>
        void Dispose();
    }
}
