using System;
using NUnit.Framework;
using BhootScope.Utils;

namespace BhootScope.Tests.EditMode
{
    /// <summary>
    /// Tests for ServiceLocator dependency injection system.
    /// </summary>
    public class ServiceLocatorTests
    {
        // Test interfaces and implementations
        private interface ITestService
        {
            string GetValue();
        }

        private class TestServiceImpl : ITestService
        {
            public string Value { get; set; } = "Default";
            public string GetValue() => Value;
        }

        private interface IAnotherService
        {
            int Compute();
        }

        private class AnotherServiceImpl : IAnotherService
        {
            public int Compute() => 42;
        }

        [SetUp]
        public void Setup()
        {
            ServiceLocator.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            ServiceLocator.Clear();
        }

        #region Registration Tests

        [Test]
        public void Register_ValidService_CanBeRetrieved()
        {
            var service = new TestServiceImpl { Value = "Test" };
            ServiceLocator.Register<ITestService>(service);

            var retrieved = ServiceLocator.Get<ITestService>();

            Assert.AreSame(service, retrieved);
            Assert.AreEqual("Test", retrieved.GetValue());
        }

        [Test]
        public void Register_NullService_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                ServiceLocator.Register<ITestService>(null));
        }

        [Test]
        public void Register_Duplicate_OverwritesExisting()
        {
            var service1 = new TestServiceImpl { Value = "First" };
            var service2 = new TestServiceImpl { Value = "Second" };

            ServiceLocator.Register<ITestService>(service1);
            ServiceLocator.Register<ITestService>(service2);

            var retrieved = ServiceLocator.Get<ITestService>();

            Assert.AreEqual("Second", retrieved.GetValue());
        }

        [Test]
        public void RegisterFactory_LazilyCreatesService()
        {
            bool factoryCalled = false;

            ServiceLocator.RegisterFactory<ITestService>(() =>
            {
                factoryCalled = true;
                return new TestServiceImpl { Value = "Lazy" };
            });

            Assert.IsFalse(factoryCalled);

            var service = ServiceLocator.Get<ITestService>();

            Assert.IsTrue(factoryCalled);
            Assert.AreEqual("Lazy", service.GetValue());
        }

        [Test]
        public void RegisterFactory_NullFactory_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                ServiceLocator.RegisterFactory<ITestService>(null));
        }

        [Test]
        public void RegisterFactory_CalledOnce_CachesResult()
        {
            int callCount = 0;

            ServiceLocator.RegisterFactory<ITestService>(() =>
            {
                callCount++;
                return new TestServiceImpl();
            });

            ServiceLocator.Get<ITestService>();
            ServiceLocator.Get<ITestService>();
            ServiceLocator.Get<ITestService>();

            Assert.AreEqual(1, callCount);
        }

        #endregion

        #region Retrieval Tests

        [Test]
        public void Get_UnregisteredService_ThrowsException()
        {
            Assert.Throws<InvalidOperationException>(() =>
                ServiceLocator.Get<ITestService>());
        }

        [Test]
        public void TryGet_RegisteredService_ReturnsTrueAndService()
        {
            var service = new TestServiceImpl();
            ServiceLocator.Register<ITestService>(service);

            bool found = ServiceLocator.TryGet<ITestService>(out var retrieved);

            Assert.IsTrue(found);
            Assert.AreSame(service, retrieved);
        }

        [Test]
        public void TryGet_UnregisteredService_ReturnsFalseAndNull()
        {
            bool found = ServiceLocator.TryGet<ITestService>(out var retrieved);

            Assert.IsFalse(found);
            Assert.IsNull(retrieved);
        }

        [Test]
        public void TryGet_WithFactory_CreatesAndReturns()
        {
            ServiceLocator.RegisterFactory<ITestService>(() =>
                new TestServiceImpl { Value = "Factory" });

            bool found = ServiceLocator.TryGet<ITestService>(out var retrieved);

            Assert.IsTrue(found);
            Assert.AreEqual("Factory", retrieved.GetValue());
        }

        #endregion

        #region IsRegistered Tests

        [Test]
        public void IsRegistered_RegisteredService_ReturnsTrue()
        {
            ServiceLocator.Register<ITestService>(new TestServiceImpl());

            Assert.IsTrue(ServiceLocator.IsRegistered<ITestService>());
        }

        [Test]
        public void IsRegistered_RegisteredFactory_ReturnsTrue()
        {
            ServiceLocator.RegisterFactory<ITestService>(() => new TestServiceImpl());

            Assert.IsTrue(ServiceLocator.IsRegistered<ITestService>());
        }

        [Test]
        public void IsRegistered_UnregisteredService_ReturnsFalse()
        {
            Assert.IsFalse(ServiceLocator.IsRegistered<ITestService>());
        }

        #endregion

        #region Unregister Tests

        [Test]
        public void Unregister_RegisteredService_RemovesIt()
        {
            ServiceLocator.Register<ITestService>(new TestServiceImpl());
            ServiceLocator.Unregister<ITestService>();

            Assert.IsFalse(ServiceLocator.IsRegistered<ITestService>());
        }

        [Test]
        public void Unregister_UnregisteredService_NoException()
        {
            Assert.DoesNotThrow(() => ServiceLocator.Unregister<ITestService>());
        }

        #endregion

        #region Clear Tests

        [Test]
        public void Clear_RemovesAllServices()
        {
            ServiceLocator.Register<ITestService>(new TestServiceImpl());
            ServiceLocator.Register<IAnotherService>(new AnotherServiceImpl());

            ServiceLocator.Clear();

            Assert.IsFalse(ServiceLocator.IsRegistered<ITestService>());
            Assert.IsFalse(ServiceLocator.IsRegistered<IAnotherService>());
        }

        #endregion

        #region Multiple Services Tests

        [Test]
        public void MultipleServices_CanBeRegisteredAndRetrieved()
        {
            var testService = new TestServiceImpl { Value = "Test" };
            var anotherService = new AnotherServiceImpl();

            ServiceLocator.Register<ITestService>(testService);
            ServiceLocator.Register<IAnotherService>(anotherService);

            Assert.AreEqual("Test", ServiceLocator.Get<ITestService>().GetValue());
            Assert.AreEqual(42, ServiceLocator.Get<IAnotherService>().Compute());
        }

        [Test]
        public void GetRegisteredTypes_ReturnsAllTypes()
        {
            ServiceLocator.Register<ITestService>(new TestServiceImpl());
            ServiceLocator.RegisterFactory<IAnotherService>(() => new AnotherServiceImpl());

            var types = ServiceLocator.GetRegisteredTypes();

            Assert.AreEqual(2, types.Length);
        }

        #endregion
    }
}
