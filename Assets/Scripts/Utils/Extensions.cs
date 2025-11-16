using UnityEngine;
using System.Collections.Generic;

namespace BhootScope.Utils
{
    /// <summary>
    /// Extension methods for common Unity types to improve code readability.
    /// </summary>
    public static class Extensions
    {
        #region Vector Extensions

        /// <summary>
        /// Returns a new Vector3 with the x component changed.
        /// </summary>
        public static Vector3 WithX(this Vector3 vector, float x)
        {
            return new Vector3(x, vector.y, vector.z);
        }

        /// <summary>
        /// Returns a new Vector3 with the y component changed.
        /// </summary>
        public static Vector3 WithY(this Vector3 vector, float y)
        {
            return new Vector3(vector.x, y, vector.z);
        }

        /// <summary>
        /// Returns a new Vector3 with the z component changed.
        /// </summary>
        public static Vector3 WithZ(this Vector3 vector, float z)
        {
            return new Vector3(vector.x, vector.y, z);
        }

        /// <summary>
        /// Converts Vector3 to Vector2 by discarding the z component.
        /// </summary>
        public static Vector2 ToVector2(this Vector3 vector)
        {
            return new Vector2(vector.x, vector.y);
        }

        /// <summary>
        /// Returns the horizontal distance between two Vector3 positions (ignores Y).
        /// </summary>
        public static float HorizontalDistance(this Vector3 from, Vector3 to)
        {
            return Vector2.Distance(
                new Vector2(from.x, from.z),
                new Vector2(to.x, to.z)
            );
        }

        #endregion

        #region Transform Extensions

        /// <summary>
        /// Resets the transform to default values (position zero, no rotation, scale one).
        /// </summary>
        public static void Reset(this Transform transform)
        {
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
        }

        /// <summary>
        /// Sets the X position of the transform.
        /// </summary>
        public static void SetX(this Transform transform, float x)
        {
            transform.position = transform.position.WithX(x);
        }

        /// <summary>
        /// Sets the Y position of the transform.
        /// </summary>
        public static void SetY(this Transform transform, float y)
        {
            transform.position = transform.position.WithY(y);
        }

        /// <summary>
        /// Sets the Z position of the transform.
        /// </summary>
        public static void SetZ(this Transform transform, float z)
        {
            transform.position = transform.position.WithZ(z);
        }

        /// <summary>
        /// Destroys all child GameObjects of this transform.
        /// </summary>
        public static void DestroyChildren(this Transform transform)
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Object.Destroy(transform.GetChild(i).gameObject);
            }
        }

        /// <summary>
        /// Immediately destroys all child GameObjects of this transform.
        /// </summary>
        public static void DestroyChildrenImmediate(this Transform transform)
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Object.DestroyImmediate(transform.GetChild(i).gameObject);
            }
        }

        /// <summary>
        /// Finds a child transform by name recursively.
        /// </summary>
        public static Transform FindDeep(this Transform parent, string name)
        {
            Transform result = parent.Find(name);
            if (result != null)
                return result;

            foreach (Transform child in parent)
            {
                result = child.FindDeep(name);
                if (result != null)
                    return result;
            }

            return null;
        }

        #endregion

        #region GameObject Extensions

        /// <summary>
        /// Gets a component or adds it if it doesn't exist.
        /// </summary>
        public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
        {
            T component = gameObject.GetComponent<T>();
            if (component == null)
            {
                component = gameObject.AddComponent<T>();
            }
            return component;
        }

        /// <summary>
        /// Checks if the GameObject has a component of type T.
        /// </summary>
        public static bool HasComponent<T>(this GameObject gameObject) where T : Component
        {
            return gameObject.GetComponent<T>() != null;
        }

        /// <summary>
        /// Sets the layer of this GameObject and all its children recursively.
        /// </summary>
        public static void SetLayerRecursively(this GameObject gameObject, int layer)
        {
            gameObject.layer = layer;
            foreach (Transform child in gameObject.transform)
            {
                child.gameObject.SetLayerRecursively(layer);
            }
        }

        #endregion

        #region Component Extensions

        /// <summary>
        /// Gets a component in parent or children recursively.
        /// </summary>
        public static T GetComponentInHierarchy<T>(this Component component) where T : Component
        {
            T result = component.GetComponent<T>();
            if (result != null)
                return result;

            result = component.GetComponentInParent<T>();
            if (result != null)
                return result;

            result = component.GetComponentInChildren<T>();
            return result;
        }

        #endregion

        #region LayerMask Extensions

        /// <summary>
        /// Checks if a LayerMask contains a specific layer.
        /// </summary>
        public static bool Contains(this LayerMask layerMask, int layer)
        {
            return (layerMask.value & (1 << layer)) != 0;
        }

        #endregion

        #region Rigidbody Extensions

        /// <summary>
        /// Changes the direction of a Rigidbody while maintaining its speed.
        /// </summary>
        public static void ChangeDirection(this Rigidbody rigidbody, Vector3 newDirection)
        {
            float currentSpeed = rigidbody.velocity.magnitude;
            rigidbody.velocity = newDirection.normalized * currentSpeed;
        }

        #endregion

        #region List Extensions

        /// <summary>
        /// Returns a random element from the list.
        /// </summary>
        public static T GetRandom<T>(this List<T> list)
        {
            if (list == null || list.Count == 0)
                return default;

            return list[Random.Range(0, list.Count)];
        }

        /// <summary>
        /// Shuffles the list in place using Fisher-Yates algorithm.
        /// </summary>
        public static void Shuffle<T>(this List<T> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = Random.Range(0, n + 1);
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }

        #endregion

        #region Array Extensions

        /// <summary>
        /// Returns a random element from the array.
        /// </summary>
        public static T GetRandom<T>(this T[] array)
        {
            if (array == null || array.Length == 0)
                return default;

            return array[Random.Range(0, array.Length)];
        }

        #endregion

        #region Color Extensions

        /// <summary>
        /// Returns a new color with modified alpha.
        /// </summary>
        public static Color WithAlpha(this Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, alpha);
        }

        #endregion

        #region String Extensions

        /// <summary>
        /// Checks if a string is null or empty.
        /// </summary>
        public static bool IsNullOrEmpty(this string str)
        {
            return string.IsNullOrEmpty(str);
        }

        /// <summary>
        /// Capitalizes the first letter of a string.
        /// </summary>
        public static string Capitalize(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            return char.ToUpper(str[0]) + str.Substring(1);
        }

        #endregion
    }
}
