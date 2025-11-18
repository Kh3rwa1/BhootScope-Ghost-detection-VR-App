using System;
using NUnit.Framework;
using BhootScope.Utils;

namespace BhootScope.Tests.EditMode
{
    /// <summary>
    /// Tests for Result and Result<T> types.
    /// </summary>
    public class ResultTests
    {
        #region Result<T> Tests

        [Test]
        public void ResultT_Success_IsSuccessTrue()
        {
            var result = Result<int>.Success(42);

            Assert.IsTrue(result.IsSuccess);
            Assert.IsFalse(result.IsFailure);
            Assert.AreEqual(42, result.Value);
            Assert.IsNull(result.Error);
        }

        [Test]
        public void ResultT_Failure_IsSuccessFalse()
        {
            var result = Result<int>.Failure("Error message");

            Assert.IsFalse(result.IsSuccess);
            Assert.IsTrue(result.IsFailure);
            Assert.AreEqual("Error message", result.Error);
        }

        [Test]
        public void ResultT_AccessValueOnFailure_ThrowsException()
        {
            var result = Result<int>.Failure("Error");

            Assert.Throws<InvalidOperationException>(() => { var _ = result.Value; });
        }

        [Test]
        public void ResultT_GetValueOrDefault_ReturnsDefaultOnFailure()
        {
            var result = Result<int>.Failure("Error");

            Assert.AreEqual(99, result.GetValueOrDefault(99));
        }

        [Test]
        public void ResultT_GetValueOrDefault_ReturnsValueOnSuccess()
        {
            var result = Result<int>.Success(42);

            Assert.AreEqual(42, result.GetValueOrDefault(99));
        }

        [Test]
        public void ResultT_OnSuccess_ExecutesOnSuccess()
        {
            var result = Result<int>.Success(42);
            int captured = 0;

            result.OnSuccess(v => captured = v);

            Assert.AreEqual(42, captured);
        }

        [Test]
        public void ResultT_OnSuccess_DoesNotExecuteOnFailure()
        {
            var result = Result<int>.Failure("Error");
            int captured = 0;

            result.OnSuccess(v => captured = v);

            Assert.AreEqual(0, captured);
        }

        [Test]
        public void ResultT_OnFailure_ExecutesOnFailure()
        {
            var result = Result<int>.Failure("Error message");
            string captured = null;

            result.OnFailure(e => captured = e);

            Assert.AreEqual("Error message", captured);
        }

        [Test]
        public void ResultT_OnFailure_DoesNotExecuteOnSuccess()
        {
            var result = Result<int>.Success(42);
            string captured = null;

            result.OnFailure(e => captured = e);

            Assert.IsNull(captured);
        }

        [Test]
        public void ResultT_Map_TransformsValueOnSuccess()
        {
            var result = Result<int>.Success(42)
                .Map(v => v.ToString());

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual("42", result.Value);
        }

        [Test]
        public void ResultT_Map_PropagatesErrorOnFailure()
        {
            var result = Result<int>.Failure("Error")
                .Map(v => v.ToString());

            Assert.IsTrue(result.IsFailure);
            Assert.AreEqual("Error", result.Error);
        }

        [Test]
        public void ResultT_Bind_ChainsResults()
        {
            var result = Result<int>.Success(42)
                .Bind(v => Result<string>.Success(v.ToString()));

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual("42", result.Value);
        }

        [Test]
        public void ResultT_Match_ReturnsSuccessValue()
        {
            var result = Result<int>.Success(42);

            string output = result.Match(
                v => $"Success: {v}",
                e => $"Failure: {e}"
            );

            Assert.AreEqual("Success: 42", output);
        }

        [Test]
        public void ResultT_Match_ReturnsFailureValue()
        {
            var result = Result<int>.Failure("Error");

            string output = result.Match(
                v => $"Success: {v}",
                e => $"Failure: {e}"
            );

            Assert.AreEqual("Failure: Error", output);
        }

        [Test]
        public void ResultT_ImplicitConversion_CreatesSuccess()
        {
            Result<int> result = 42;

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(42, result.Value);
        }

        #endregion

        #region Result Tests

        [Test]
        public void Result_Success_IsSuccessTrue()
        {
            var result = Result.Success();

            Assert.IsTrue(result.IsSuccess);
            Assert.IsFalse(result.IsFailure);
            Assert.IsNull(result.Error);
        }

        [Test]
        public void Result_Failure_IsSuccessFalse()
        {
            var result = Result.Failure("Error message");

            Assert.IsFalse(result.IsSuccess);
            Assert.IsTrue(result.IsFailure);
            Assert.AreEqual("Error message", result.Error);
        }

        [Test]
        public void Result_OnSuccess_ExecutesOnSuccess()
        {
            var result = Result.Success();
            bool executed = false;

            result.OnSuccess(() => executed = true);

            Assert.IsTrue(executed);
        }

        [Test]
        public void Result_OnFailure_ExecutesOnFailure()
        {
            var result = Result.Failure("Error");
            string captured = null;

            result.OnFailure(e => captured = e);

            Assert.AreEqual("Error", captured);
        }

        [Test]
        public void Result_WithValue_ConvertsToResultT()
        {
            var result = Result.Success().WithValue(42);

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(42, result.Value);
        }

        [Test]
        public void Result_Match_ReturnsCorrectValue()
        {
            var success = Result.Success();
            var failure = Result.Failure("Error");

            Assert.AreEqual("OK", success.Match(() => "OK", e => e));
            Assert.AreEqual("Error", failure.Match(() => "OK", e => e));
        }

        #endregion

        #region ResultExtensions Tests

        [Test]
        public void Combine_AllSuccess_ReturnsSuccess()
        {
            var results = new[]
            {
                Result.Success(),
                Result.Success(),
                Result.Success()
            };

            var combined = ResultExtensions.Combine(results);

            Assert.IsTrue(combined.IsSuccess);
        }

        [Test]
        public void Combine_AnyFailure_ReturnsFailure()
        {
            var results = new[]
            {
                Result.Success(),
                Result.Failure("Error"),
                Result.Success()
            };

            var combined = ResultExtensions.Combine(results);

            Assert.IsTrue(combined.IsFailure);
            Assert.AreEqual("Error", combined.Error);
        }

        [Test]
        public void Try_SuccessfulFunction_ReturnsSuccess()
        {
            var result = ResultExtensions.Try(() => 42);

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(42, result.Value);
        }

        [Test]
        public void Try_ThrowingFunction_ReturnsFailure()
        {
            var result = ResultExtensions.Try<int>(() => throw new Exception("Test error"));

            Assert.IsTrue(result.IsFailure);
            Assert.IsTrue(result.Error.Contains("Test error"));
        }

        [Test]
        public void TryAction_SuccessfulAction_ReturnsSuccess()
        {
            int value = 0;
            var result = ResultExtensions.Try(() => value = 42);

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(42, value);
        }

        [Test]
        public void TryAction_ThrowingAction_ReturnsFailure()
        {
            var result = ResultExtensions.Try(() => throw new Exception("Test error"));

            Assert.IsTrue(result.IsFailure);
        }

        #endregion
    }
}
