
namespace LogServer
{
    public class LoggedBreadcrumbIdSource : LogEntryIdSource
    {
        private static LoggedBreadcrumbIdSource _Instance = new LoggedBreadcrumbIdSource();
        public static LoggedBreadcrumbIdSource Instance { get { return _Instance; } }
    }
}
