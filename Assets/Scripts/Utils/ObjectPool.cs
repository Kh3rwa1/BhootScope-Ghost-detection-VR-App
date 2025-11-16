using System;
using System.Collections.Generic;
using UnityEngine;

namespace BhootScope.Utils
{
    /// <summary>
    /// Generic object pool for reusing GameObjects to improve performance.
    /// Reduces garbage collection by reusing objects instead of instantiating/destroying.
    /// </summary>
    /// <typeparam name="T">The type of component to pool</typeparam>
    public class ObjectPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly Queue<T> _availableObjects = new Queue<T>();
        private readonly HashSet<T> _activeObjects = new HashSet<T>();
        private readonly int _initialSize;
        private readonly int _maxSize;
        private readonly bool _autoExpand;

        /// <summary>
        /// Gets the number of available objects in the pool.
        /// </summary>
        public int AvailableCount => _availableObjects.Count;

        /// <summary>
        /// Gets the number of active objects from the pool.
        /// </summary>
        public int ActiveCount => _activeObjects.Count;

        /// <summary>
        /// Gets the total number of objects (active + available).
        /// </summary>
        public int TotalCount => ActiveCount + AvailableCount;

        /// <summary>
        /// Creates a new object pool.
        /// </summary>
        /// <param name="prefab">The prefab to instantiate</param>
        /// <param name="initialSize">Initial number of objects to create</param>
        /// <param name="maxSize">Maximum pool size (0 = unlimited)</param>
        /// <param name="autoExpand">Whether to create new objects when pool is empty</param>
        /// <param name="parent">Parent transform for pooled objects</param>
        public ObjectPool(T prefab, int initialSize = 10, int maxSize = 100, bool autoExpand = true, Transform parent = null)
        {
            if (prefab == null)
                throw new ArgumentNullException(nameof(prefab), "Prefab cannot be null");

            if (initialSize < 0)
                throw new ArgumentException("Initial size cannot be negative", nameof(initialSize));

            if (maxSize < 0)
                throw new ArgumentException("Max size cannot be negative", nameof(maxSize));

            _prefab = prefab;
            _initialSize = initialSize;
            _maxSize = maxSize;
            _autoExpand = autoExpand;
            _parent = parent;

            // Pre-populate pool
            for (int i = 0; i < initialSize; i++)
            {
                CreateNewObject();
            }

            Logger.LogDebug($"ObjectPool<{typeof(T).Name}> initialized with {initialSize} objects");
        }

        /// <summary>
        /// Gets an object from the pool. Creates new one if pool is empty and auto-expand is enabled.
        /// </summary>
        /// <param name="position">World position to place the object</param>
        /// <param name="rotation">World rotation to apply to the object</param>
        /// <returns>The pooled object, or null if pool is exhausted</returns>
        public T Get(Vector3 position = default, Quaternion rotation = default)
        {
            T obj;

            if (_availableObjects.Count > 0)
            {
                obj = _availableObjects.Dequeue();
            }
            else if (_autoExpand && (_maxSize == 0 || TotalCount < _maxSize))
            {
                obj = CreateNewObject();
                Logger.LogDebug($"ObjectPool<{typeof(T).Name}> auto-expanded. Total: {TotalCount}");
            }
            else
            {
                Logger.LogWarning($"ObjectPool<{typeof(T).Name}> exhausted. Consider increasing max size.");
                return null;
            }

            // Activate and position object
            obj.gameObject.SetActive(true);
            obj.transform.position = position;
            obj.transform.rotation = rotation == default ? Quaternion.identity : rotation;

            _activeObjects.Add(obj);

            return obj;
        }

        /// <summary>
        /// Gets an object from the pool with a parent transform.
        /// </summary>
        public T Get(Transform parent, Vector3 localPosition = default, Quaternion localRotation = default)
        {
            T obj = Get();
            if (obj != null)
            {
                obj.transform.SetParent(parent);
                obj.transform.localPosition = localPosition;
                obj.transform.localRotation = localRotation == default ? Quaternion.identity : localRotation;
            }
            return obj;
        }

        /// <summary>
        /// Returns an object to the pool.
        /// </summary>
        /// <param name="obj">The object to return</param>
        public void Return(T obj)
        {
            if (obj == null)
            {
                Logger.LogWarning("Attempted to return null object to pool");
                return;
            }

            if (!_activeObjects.Remove(obj))
            {
                Logger.LogWarning($"Object {obj.name} was not from this pool");
                return;
            }

            // Reset object state
            obj.gameObject.SetActive(false);
            obj.transform.SetParent(_parent);

            _availableObjects.Enqueue(obj);
        }

        /// <summary>
        /// Returns all active objects to the pool.
        /// </summary>
        public void ReturnAll()
        {
            // Create a copy to avoid modification during iteration
            var activeObjectsCopy = new List<T>(_activeObjects);

            foreach (var obj in activeObjectsCopy)
            {
                Return(obj);
            }

            Logger.LogDebug($"ObjectPool<{typeof(T).Name}> returned all {activeObjectsCopy.Count} objects");
        }

        /// <summary>
        /// Creates a new object and adds it to the available queue.
        /// </summary>
        private T CreateNewObject()
        {
            var obj = UnityEngine.Object.Instantiate(_prefab, _parent);
            obj.gameObject.SetActive(false);
            obj.name = $"{_prefab.name}_Pooled_{TotalCount}";

            _availableObjects.Enqueue(obj);

            return obj;
        }

        /// <summary>
        /// Clears the pool and destroys all objects.
        /// </summary>
        public void Clear()
        {
            // Destroy available objects
            while (_availableObjects.Count > 0)
            {
                var obj = _availableObjects.Dequeue();
                if (obj != null)
                {
                    UnityEngine.Object.Destroy(obj.gameObject);
                }
            }

            // Destroy active objects
            foreach (var obj in _activeObjects)
            {
                if (obj != null)
                {
                    UnityEngine.Object.Destroy(obj.gameObject);
                }
            }

            _activeObjects.Clear();

            Logger.LogDebug($"ObjectPool<{typeof(T).Name}> cleared");
        }

        /// <summary>
        /// Prewarms the pool by creating additional objects.
        /// </summary>
        /// <param name="count">Number of additional objects to create</param>
        public void Prewarm(int count)
        {
            if (count <= 0)
                return;

            int objectsToCreate = _maxSize > 0
                ? Math.Min(count, _maxSize - TotalCount)
                : count;

            for (int i = 0; i < objectsToCreate; i++)
            {
                CreateNewObject();
            }

            Logger.LogDebug($"ObjectPool<{typeof(T).Name}> prewarmed with {objectsToCreate} objects. Total: {TotalCount}");
        }
    }

    /// <summary>
    /// Poolable component interface for objects that need custom reset logic.
    /// </summary>
    public interface IPoolable
    {
        /// <summary>
        /// Called when object is retrieved from pool.
        /// </summary>
        void OnSpawn();

        /// <summary>
        /// Called when object is returned to pool.
        /// </summary>
        void OnDespawn();
    }
}
