using NUnit.Framework;
using UnityEngine;
using BhootScope.Utils;

namespace BhootScope.Tests.EditMode
{
    /// <summary>
    /// Edit mode tests for utility classes and extension methods.
    /// </summary>
    public class UtilsTests
    {
        [Test]
        public void Vector3_WithX_ReturnsCorrectVector()
        {
            // Arrange
            Vector3 original = new Vector3(1, 2, 3);

            // Act
            Vector3 result = original.WithX(5);

            // Assert
            Assert.AreEqual(5, result.x);
            Assert.AreEqual(2, result.y);
            Assert.AreEqual(3, result.z);
        }

        [Test]
        public void Vector3_WithY_ReturnsCorrectVector()
        {
            // Arrange
            Vector3 original = new Vector3(1, 2, 3);

            // Act
            Vector3 result = original.WithY(5);

            // Assert
            Assert.AreEqual(1, result.x);
            Assert.AreEqual(5, result.y);
            Assert.AreEqual(3, result.z);
        }

        [Test]
        public void Vector3_WithZ_ReturnsCorrectVector()
        {
            // Arrange
            Vector3 original = new Vector3(1, 2, 3);

            // Act
            Vector3 result = original.WithZ(5);

            // Assert
            Assert.AreEqual(1, result.x);
            Assert.AreEqual(2, result.y);
            Assert.AreEqual(5, result.z);
        }

        [Test]
        public void Vector3_ToVector2_ConvertsCorrectly()
        {
            // Arrange
            Vector3 vector3 = new Vector3(3, 4, 5);

            // Act
            Vector2 result = vector3.ToVector2();

            // Assert
            Assert.AreEqual(3, result.x);
            Assert.AreEqual(4, result.y);
        }

        [Test]
        public void Vector3_HorizontalDistance_CalculatesCorrectly()
        {
            // Arrange
            Vector3 from = new Vector3(0, 0, 0);
            Vector3 to = new Vector3(3, 10, 4); // Y difference should be ignored

            // Act
            float distance = from.HorizontalDistance(to);

            // Assert
            Assert.AreEqual(5f, distance, 0.001f); // 3-4-5 triangle
        }

        [Test]
        public void Color_WithAlpha_ModifiesAlphaOnly()
        {
            // Arrange
            Color original = new Color(0.5f, 0.6f, 0.7f, 1f);

            // Act
            Color result = original.WithAlpha(0.3f);

            // Assert
            Assert.AreEqual(0.5f, result.r);
            Assert.AreEqual(0.6f, result.g);
            Assert.AreEqual(0.7f, result.b);
            Assert.AreEqual(0.3f, result.a);
        }

        [Test]
        public void String_IsNullOrEmpty_ReturnsTrueForNull()
        {
            // Arrange
            string nullString = null;

            // Act
            bool result = nullString.IsNullOrEmpty();

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void String_IsNullOrEmpty_ReturnsTrueForEmpty()
        {
            // Arrange
            string emptyString = "";

            // Act
            bool result = emptyString.IsNullOrEmpty();

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void String_IsNullOrEmpty_ReturnsFalseForNonEmpty()
        {
            // Arrange
            string nonEmptyString = "Hello";

            // Act
            bool result = nonEmptyString.IsNullOrEmpty();

            // Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void String_Capitalize_CapitalizesFirstLetter()
        {
            // Arrange
            string input = "hello world";

            // Act
            string result = input.Capitalize();

            // Assert
            Assert.AreEqual("Hello world", result);
        }

        [Test]
        public void String_Capitalize_HandlesEmptyString()
        {
            // Arrange
            string input = "";

            // Act
            string result = input.Capitalize();

            // Assert
            Assert.AreEqual("", result);
        }

        [Test]
        public void String_Capitalize_HandlesSingleCharacter()
        {
            // Arrange
            string input = "a";

            // Act
            string result = input.Capitalize();

            // Assert
            Assert.AreEqual("A", result);
        }
    }
}
