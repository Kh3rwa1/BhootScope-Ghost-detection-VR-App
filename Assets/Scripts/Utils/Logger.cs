using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace BhootScope.Utils
{
    /// <summary>
    /// Log levels for categorizing log messages.
    /// </summary>
    public enum LogLevel
    {
        Debug = 0,
        Info = 1,
        Warning = 2,
        Error = 3,
        Fatal = 4
    }

    /// <summary>
    /// Centralized logging system with file output and configurable log levels.
    /// Provides structured logging for debugging and production monitoring.
    /// </summary>
    public class Logger : Singleton<Logger>
    {
        [Header("Logging Configuration")]
        [SerializeField] private LogLevel _minimumLogLevel = LogLevel.Debug;
        [SerializeField] private bool _logToFile = true;
        [SerializeField] private bool _includeTimestamp = true;
        [SerializeField] private bool _includeStackTrace = false;
        [SerializeField] private int _maxLogFileSize = 10485760; // 10MB

        private string _logFilePath;
        private StreamWriter _logFileWriter;
        private readonly StringBuilder _stringBuilder = new StringBuilder();
        private readonly object _fileLock = new object();

        protected override void Awake()
        {
            base.Awake();
            InitializeLogger();
        }

        /// <summary>
        /// Initializes the logger and creates log file if enabled.
        /// </summary>
        private void InitializeLogger()
        {
            if (_logToFile)
            {
                try
                {
                    string logDirectory = Path.Combine(Application.persistentDataPath, "Logs");
                    if (!Directory.Exists(logDirectory))
                    {
                        Directory.CreateDirectory(logDirectory);
                    }

                    string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                    _logFilePath = Path.Combine(logDirectory, $"bhootscope_{timestamp}.log");

                    _logFileWriter = new StreamWriter(_logFilePath, true, Encoding.UTF8)
                    {
                        AutoFlush = true
                    };

                    WriteToFile("=== BhootScope Logging Started ===");
                    WriteToFile($"Unity Version: {Application.unityVersion}");
                    WriteToFile($"Platform: {Application.platform}");
                    WriteToFile($"Device Model: {SystemInfo.deviceModel}");
                    WriteToFile($"Start Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    WriteToFile("=====================================\n");
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[Logger] Failed to initialize log file: {ex.Message}");
                    _logToFile = false;
                }
            }
        }

        /// <summary>
        /// Logs a debug message.
        /// </summary>
        public static void LogDebug(string message, UnityEngine.Object context = null)
        {
            Instance?.Log(LogLevel.Debug, message, context);
        }

        /// <summary>
        /// Logs an informational message.
        /// </summary>
        public static void LogInfo(string message, UnityEngine.Object context = null)
        {
            Instance?.Log(LogLevel.Info, message, context);
        }

        /// <summary>
        /// Logs a warning message.
        /// </summary>
        public static void LogWarning(string message, UnityEngine.Object context = null)
        {
            Instance?.Log(LogLevel.Warning, message, context);
        }

        /// <summary>
        /// Logs an error message.
        /// </summary>
        public static void LogError(string message, UnityEngine.Object context = null)
        {
            Instance?.Log(LogLevel.Error, message, context);
        }

        /// <summary>
        /// Logs a fatal error message.
        /// </summary>
        public static void LogFatal(string message, UnityEngine.Object context = null)
        {
            Instance?.Log(LogLevel.Fatal, message, context);
        }

        /// <summary>
        /// Logs an exception with context.
        /// </summary>
        public static void LogException(Exception exception, UnityEngine.Object context = null)
        {
            Instance?.Log(LogLevel.Error, $"Exception: {exception.GetType().Name} - {exception.Message}\n{exception.StackTrace}", context);
        }

        /// <summary>
        /// Internal log method that formats and outputs log messages.
        /// </summary>
        private void Log(LogLevel level, string message, UnityEngine.Object context = null)
        {
            if (level < _minimumLogLevel)
                return;

            try
            {
                string formattedMessage = FormatLogMessage(level, message);

                // Log to Unity console
                switch (level)
                {
                    case LogLevel.Debug:
                    case LogLevel.Info:
                        Debug.Log(formattedMessage, context);
                        break;
                    case LogLevel.Warning:
                        Debug.LogWarning(formattedMessage, context);
                        break;
                    case LogLevel.Error:
                    case LogLevel.Fatal:
                        Debug.LogError(formattedMessage, context);
                        break;
                }

                // Log to file
                if (_logToFile)
                {
                    WriteToFile(formattedMessage);
                    CheckLogFileSize();
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Logger] Failed to log message: {ex.Message}");
            }
        }

        /// <summary>
        /// Formats a log message with timestamp and log level.
        /// </summary>
        private string FormatLogMessage(LogLevel level, string message)
        {
            _stringBuilder.Clear();

            if (_includeTimestamp)
            {
                _stringBuilder.Append($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] ");
            }

            _stringBuilder.Append($"[{level.ToString().ToUpper()}] ");
            _stringBuilder.Append(message);

            if (_includeStackTrace && (level == LogLevel.Error || level == LogLevel.Fatal))
            {
                _stringBuilder.AppendLine();
                _stringBuilder.Append(Environment.StackTrace);
            }

            return _stringBuilder.ToString();
        }

        /// <summary>
        /// Writes a message to the log file.
        /// </summary>
        private void WriteToFile(string message)
        {
            if (_logFileWriter == null)
                return;

            lock (_fileLock)
            {
                try
                {
                    _logFileWriter.WriteLine(message);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[Logger] Failed to write to log file: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Checks log file size and rotates if necessary.
        /// </summary>
        private void CheckLogFileSize()
        {
            try
            {
                FileInfo fileInfo = new FileInfo(_logFilePath);
                if (fileInfo.Exists && fileInfo.Length > _maxLogFileSize)
                {
                    _logFileWriter?.Close();
                    string archivedPath = _logFilePath.Replace(".log", "_archived.log");
                    File.Move(_logFilePath, archivedPath);
                    InitializeLogger();
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Logger] Failed to rotate log file: {ex.Message}");
            }
        }

        /// <summary>
        /// Sets the minimum log level for filtering messages.
        /// </summary>
        public void SetMinimumLogLevel(LogLevel level)
        {
            _minimumLogLevel = level;
            LogInfo($"Minimum log level set to {level}");
        }

        /// <summary>
        /// Flushes and closes the log file.
        /// </summary>
        protected override void OnDestroy()
        {
            base.OnDestroy();

            if (_logFileWriter != null)
            {
                lock (_fileLock)
                {
                    WriteToFile("\n=== BhootScope Logging Ended ===");
                    WriteToFile($"End Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    _logFileWriter.Close();
                    _logFileWriter = null;
                }
            }
        }

        protected override void OnApplicationQuit()
        {
            base.OnApplicationQuit();

            if (_logFileWriter != null)
            {
                lock (_fileLock)
                {
                    WriteToFile("\n=== Application Quit ===");
                    _logFileWriter.Flush();
                }
            }
        }
    }
}
