using System;

namespace BhootScope.Utils
{
    /// <summary>
    /// Represents the result of an operation that can either succeed or fail.
    /// Implements the Result pattern for better error handling.
    /// </summary>
    /// <typeparam name="T">The type of the value on success</typeparam>
    public readonly struct Result<T>
    {
        private readonly T _value;
        private readonly string _error;
        private readonly bool _isSuccess;

        private Result(T value)
        {
            _value = value;
            _error = null;
            _isSuccess = true;
        }

        private Result(string error)
        {
            _value = default;
            _error = error ?? "Unknown error";
            _isSuccess = false;
        }

        /// <summary>
        /// Gets whether the operation was successful.
        /// </summary>
        public bool IsSuccess => _isSuccess;

        /// <summary>
        /// Gets whether the operation failed.
        /// </summary>
        public bool IsFailure => !_isSuccess;

        /// <summary>
        /// Gets the value if successful, throws if failed.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when accessing value of a failed result</exception>
        public T Value
        {
            get
            {
                if (!_isSuccess)
                    throw new InvalidOperationException($"Cannot access value of a failed result. Error: {_error}");
                return _value;
            }
        }

        /// <summary>
        /// Gets the error message if failed, null if successful.
        /// </summary>
        public string Error => _error;

        /// <summary>
        /// Creates a successful result with a value.
        /// </summary>
        public static Result<T> Success(T value) => new Result<T>(value);

        /// <summary>
        /// Creates a failed result with an error message.
        /// </summary>
        public static Result<T> Failure(string error) => new Result<T>(error);

        /// <summary>
        /// Gets the value or a default value if failed.
        /// </summary>
        public T GetValueOrDefault(T defaultValue = default)
        {
            return _isSuccess ? _value : defaultValue;
        }

        /// <summary>
        /// Executes an action if the result is successful.
        /// </summary>
        public Result<T> OnSuccess(Action<T> action)
        {
            if (_isSuccess)
            {
                action?.Invoke(_value);
            }
            return this;
        }

        /// <summary>
        /// Executes an action if the result is a failure.
        /// </summary>
        public Result<T> OnFailure(Action<string> action)
        {
            if (!_isSuccess)
            {
                action?.Invoke(_error);
            }
            return this;
        }

        /// <summary>
        /// Maps the value to a new type if successful.
        /// </summary>
        public Result<TNew> Map<TNew>(Func<T, TNew> mapper)
        {
            if (!_isSuccess)
                return Result<TNew>.Failure(_error);

            try
            {
                return Result<TNew>.Success(mapper(_value));
            }
            catch (Exception ex)
            {
                return Result<TNew>.Failure(ex.Message);
            }
        }

        /// <summary>
        /// Binds to another result if successful.
        /// </summary>
        public Result<TNew> Bind<TNew>(Func<T, Result<TNew>> binder)
        {
            if (!_isSuccess)
                return Result<TNew>.Failure(_error);

            return binder(_value);
        }

        /// <summary>
        /// Matches on success or failure with custom handlers.
        /// </summary>
        public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<string, TResult> onFailure)
        {
            return _isSuccess ? onSuccess(_value) : onFailure(_error);
        }

        /// <summary>
        /// Implicit conversion from value to successful result.
        /// </summary>
        public static implicit operator Result<T>(T value) => Success(value);

        public override string ToString()
        {
            return _isSuccess ? $"Success({_value})" : $"Failure({_error})";
        }
    }

    /// <summary>
    /// Represents the result of an operation without a return value.
    /// </summary>
    public readonly struct Result
    {
        private readonly string _error;
        private readonly bool _isSuccess;

        private Result(bool isSuccess, string error = null)
        {
            _isSuccess = isSuccess;
            _error = error;
        }

        /// <summary>
        /// Gets whether the operation was successful.
        /// </summary>
        public bool IsSuccess => _isSuccess;

        /// <summary>
        /// Gets whether the operation failed.
        /// </summary>
        public bool IsFailure => !_isSuccess;

        /// <summary>
        /// Gets the error message if failed, null if successful.
        /// </summary>
        public string Error => _error;

        /// <summary>
        /// Creates a successful result.
        /// </summary>
        public static Result Success() => new Result(true);

        /// <summary>
        /// Creates a failed result with an error message.
        /// </summary>
        public static Result Failure(string error) => new Result(false, error ?? "Unknown error");

        /// <summary>
        /// Executes an action if the result is successful.
        /// </summary>
        public Result OnSuccess(Action action)
        {
            if (_isSuccess)
            {
                action?.Invoke();
            }
            return this;
        }

        /// <summary>
        /// Executes an action if the result is a failure.
        /// </summary>
        public Result OnFailure(Action<string> action)
        {
            if (!_isSuccess)
            {
                action?.Invoke(_error);
            }
            return this;
        }

        /// <summary>
        /// Converts to a Result with value.
        /// </summary>
        public Result<T> WithValue<T>(T value)
        {
            return _isSuccess ? Result<T>.Success(value) : Result<T>.Failure(_error);
        }

        /// <summary>
        /// Matches on success or failure with custom handlers.
        /// </summary>
        public TResult Match<TResult>(Func<TResult> onSuccess, Func<string, TResult> onFailure)
        {
            return _isSuccess ? onSuccess() : onFailure(_error);
        }

        public override string ToString()
        {
            return _isSuccess ? "Success" : $"Failure({_error})";
        }
    }

    /// <summary>
    /// Extension methods for Result types.
    /// </summary>
    public static class ResultExtensions
    {
        /// <summary>
        /// Combines multiple results into one.
        /// </summary>
        public static Result Combine(params Result[] results)
        {
            foreach (var result in results)
            {
                if (result.IsFailure)
                    return Result.Failure(result.Error);
            }
            return Result.Success();
        }

        /// <summary>
        /// Wraps a function that might throw in a Result.
        /// </summary>
        public static Result<T> Try<T>(Func<T> func)
        {
            try
            {
                return Result<T>.Success(func());
            }
            catch (Exception ex)
            {
                Logger.LogError($"Result.Try caught exception: {ex.Message}");
                return Result<T>.Failure(ex.Message);
            }
        }

        /// <summary>
        /// Wraps an action that might throw in a Result.
        /// </summary>
        public static Result Try(Action action)
        {
            try
            {
                action();
                return Result.Success();
            }
            catch (Exception ex)
            {
                Logger.LogError($"Result.Try caught exception: {ex.Message}");
                return Result.Failure(ex.Message);
            }
        }
    }
}
