using System;

namespace WebConsole.Infrastructure.Codes
{
    public enum NotificationMessageType
    {
        Info,
        Success,
        Error,
        Warning
    }


    public interface INotificationService
    {
        event Action<string, NotificationMessageType>? OnNotify;
        void Info(string message);
        void Success(string message);
        void Error(string message);
        void Warning(string message);
    }

    public class NotificationService : INotificationService
    {
        public event Action<string, NotificationMessageType>? OnNotify;

        public void Info(string message)
        {
            OnNotify?.Invoke(message, NotificationMessageType.Info);
        }
        public void Success(string message)
        {
            OnNotify?.Invoke(message, NotificationMessageType.Success);
        }
        public void Error(string message)
        {
            OnNotify?.Invoke(message, NotificationMessageType.Error);
        }
        public void Warning(string message)
        {
            OnNotify?.Invoke(message, NotificationMessageType.Warning);
        }
    }
}