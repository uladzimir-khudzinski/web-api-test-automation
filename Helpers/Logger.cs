namespace BooksTests.Helpers
{
    public class Logger
    {
        private static string? _logFilePath;

        public static void Initialize()
        {
            var logsDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
            if (!Directory.Exists(logsDirectory))
            {
                Directory.CreateDirectory(logsDirectory);
            }

            _logFilePath = Path.Combine(logsDirectory, $"TestLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
        }

        public static void Log(string message)
        {
            var logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            Console.WriteLine(logMessage);
            if (_logFilePath != null)
            {
                File.AppendAllText(_logFilePath, logMessage + Environment.NewLine);
            }
        }

        public static void LogRequest(string method, string endpoint, object? body = null)
        {
            Log($"REQUEST: {method} {endpoint}");
            if (body != null)
            {
                Log($"BODY: {Newtonsoft.Json.JsonConvert.SerializeObject(body)}");
            }
        }

        public static void LogResponse(int statusCode, string content)
        {
            Log($"RESPONSE: Status {statusCode}");
            if (!string.IsNullOrEmpty(content))
            {
                Log($"CONTENT: {content}");
            }
        }
    }
}
