
namespace LogServer
{
    public class LoggedErrorIdSource : LogEntryIdSource
    {
        private static LoggedErrorIdSource _Instance = new LoggedErrorIdSource();
        public static LoggedErrorIdSource Instance { get { return _Instance; } }
    }
}
