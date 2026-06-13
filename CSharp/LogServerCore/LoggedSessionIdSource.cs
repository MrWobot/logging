
namespace LogServer
{
    public class LoggedSessionIdSource : LogEntryIdSource
    {
        private static LoggedSessionIdSource _Instance = new LoggedSessionIdSource();
        public static LoggedSessionIdSource Instance { get { return _Instance; } }
    }
}
