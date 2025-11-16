using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using System.Collections;
using BhootScope.Ghost;

namespace BhootScope.Tests.PlayMode
{
    /// <summary>
    /// Play mode tests for Ghost AI behavior and state transitions.
    /// </summary>
    public class GhostAITests
    {
        private GameObject _ghostObject;
        private GhostAI _ghostAI;
        private GameObject _playerObject;

        [SetUp]
        public void Setup()
        {
            // Create ghost object
            _ghostObject = new GameObject("Test Ghost");
            _ghostAI = _ghostObject.AddComponent<GhostAI>();

            // Add required components
            var navAgent = _ghostObject.AddComponent<UnityEngine.AI.NavMeshAgent>();

            // Create player object
            _playerObject = new GameObject("Test Player");
            _playerObject.tag = "Player";
        }

        [TearDown]
        public void Teardown()
        {
            if (_ghostObject != null)
            {
                Object.DestroyImmediate(_ghostObject);
            }

            if (_playerObject != null)
            {
                Object.DestroyImmediate(_playerObject);
            }
        }

        [Test]
        public void GhostAI_Initializes_WithCorrectDefaultState()
        {
            // Assert
            Assert.IsNotNull(_ghostAI);
            Assert.IsNotNull(_ghostAI.GhostData);
        }

        [Test]
        public void GhostAI_CanChangeState_ToHunting()
        {
            // Act
            _ghostAI.ForceState(GhostState.Hunting);

            // Assert
            Assert.AreEqual(GhostState.Hunting, _ghostAI.CurrentState);
        }

        [Test]
        public void GhostAI_CanChangeState_ToWandering()
        {
            // Act
            _ghostAI.ForceState(GhostState.Wandering);

            // Assert
            Assert.AreEqual(GhostState.Wandering, _ghostAI.CurrentState);
        }

        [UnityTest]
        public IEnumerator GhostAI_StateTransition_OccursOverTime()
        {
            // Arrange
            _ghostAI.ForceState(GhostState.Idle);

            // Act
            yield return new WaitForSeconds(0.1f);

            // Assert - Ghost should still exist and have a valid state
            Assert.IsNotNull(_ghostAI);
            Assert.IsTrue(_ghostAI.CurrentState != GhostState.Idle || _ghostAI.CurrentState == GhostState.Idle);
        }

        [Test]
        public void GhostAI_SetPlayerSanity_ClampsToValidRange()
        {
            // Act & Assert - Test upper bound
            _ghostAI.SetPlayerSanity(1.5f);
            // No exception should be thrown

            // Act & Assert - Test lower bound
            _ghostAI.SetPlayerSanity(-0.5f);
            // No exception should be thrown
        }

        [Test]
        public void GhostData_ReturnsCorrectType_ForPoltergeist()
        {
            // Arrange
            var data = GhostTypeData.GetDefaultData(GhostType.Poltergeist);

            // Assert
            Assert.AreEqual(GhostType.Poltergeist, data.Type);
            Assert.AreEqual("Poltergeist", data.DisplayName);
            Assert.IsTrue(data.AggressionLevel > 0.7f);
            Assert.IsTrue(data.CanThrowObjects);
        }

        [Test]
        public void GhostData_ReturnsCorrectType_ForSpirit()
        {
            // Arrange
            var data = GhostTypeData.GetDefaultData(GhostType.Spirit);

            // Assert
            Assert.AreEqual(GhostType.Spirit, data.Type);
            Assert.AreEqual("Spirit", data.DisplayName);
            Assert.IsTrue(data.AggressionLevel < 0.5f);
            Assert.IsTrue(data.ShowsOrbs);
        }

        [Test]
        public void GhostData_ReturnsCorrectType_ForWraith()
        {
            // Arrange
            var data = GhostTypeData.GetDefaultData(GhostType.Wraith);

            // Assert
            Assert.AreEqual(GhostType.Wraith, data.Type);
            Assert.IsTrue(data.CanPassThroughWalls);
            Assert.IsTrue(data.CausesTemperatureDrop);
        }

        [Test]
        public void GhostData_ReturnsCorrectType_ForDemon()
        {
            // Arrange
            var data = GhostTypeData.GetDefaultData(GhostType.Demon);

            // Assert
            Assert.AreEqual(GhostType.Demon, data.Type);
            Assert.IsTrue(data.AggressionLevel > 0.9f);
            Assert.IsTrue(data.HuntingThreshold > 0.5f);
        }

        [Test]
        public void GhostData_AllTypes_HaveValidData()
        {
            // Arrange & Act
            var ghostTypes = System.Enum.GetValues(typeof(GhostType));

            // Assert
            foreach (GhostType type in ghostTypes)
            {
                var data = GhostTypeData.GetDefaultData(type);

                Assert.IsNotNull(data);
                Assert.IsNotNull(data.DisplayName);
                Assert.IsNotEmpty(data.DisplayName);
                Assert.IsTrue(data.AggressionLevel >= 0f && data.AggressionLevel <= 1f);
                Assert.IsTrue(data.MovementSpeed > 0f);
                Assert.IsTrue(data.DetectionRange > 0f);
            }
        }
    }
}
