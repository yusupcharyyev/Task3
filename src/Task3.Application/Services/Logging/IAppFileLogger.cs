namespace Task3.Services.Logging
{
    public interface IAppFileLogger
    {
        void LogInfo(string message);
        void LogWarning(string message, Exception ex = null);
        void LogError(string message, Exception ex = null);
    }
}
