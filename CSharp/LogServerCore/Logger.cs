using Core.Timing;
using Initialization.Exceptions;
using Logging_ClientFriendly.Messages;
using LogServerCore.DAL;

namespace LogServer
{
    public class Logger
    {
        private static Logger _Instance;
        public static Logger Initialize() {
            if (_Instance != null) throw new AlreadyInitializedException(nameof(Logger));
            _Instance = new Logger();
            return _Instance;
        }
        public static Logger Instance { get {
                if (_Instance == null)
                    throw new NotInitializedException(nameof(Logger));
                return _Instance;
            } }
        private DalLogs _DalLogs;
        #region Errors
        #endregion

        #region Sessions
        #endregion Sessions
        #region Breadcrumbs
        #endregion
        private Logger()
        {
            _DalLogs = DalLogs.Instance;
        }
        public void Log(LoggedError loggedError) {
            loggedError.AtServerUTC = TimeHelper.MillisecondsNow;
            loggedError.CalculateHashes();
            long identifier = LoggedErrorIdSource.Instance.NextId();
            loggedError.Id = identifier;
            _DalLogs.Log(loggedError);
        }
        public long Log(LoggedSession loggedSession)
        {
            loggedSession.AtServerUTC = TimeHelper.MillisecondsNow;
            long identifier = LoggedSessionIdSource.Instance.NextId();
            loggedSession.Id = identifier;
            _DalLogs.Log(loggedSession);
            return identifier;
        }
        public void Log(Breadcrumb breadcrumb)
        {
            breadcrumb.AtServerUTC = TimeHelper.MillisecondsNow;
            breadcrumb.CalculateHashes();
            long identifier = LoggedBreadcrumbIdSource.Instance.NextId();
            breadcrumb.Id = identifier;
            _DalLogs.Log(breadcrumb);
        }
        public long[] GetErrorIds(int nEntries)
        {
            return _DalLogs.GetErrorIds(nEntries);
        }
        public long[] GetErrorIdsForSession(long sessionId)
        {
            return _DalLogs.GetErrorIdsForSession(sessionId);
        }
        public LoggedError GetError(long id)
        {
            return _DalLogs.GetError(id);
        }
        public long[] GetSessionIds(int nEntries)
        {
            return _DalLogs.GetSessionIds(nEntries);
        }
        public LoggedSession GetSession(long id)
        {
            return _DalLogs.GetSession(id);
        }
        public long[] GetBreadcrumbIdsForSession(long sessionId)
        {
            return _DalLogs.GetBreadcrumbIdsForSession(sessionId);
        }
        public Breadcrumb GetBreadcrumb(long id)
        {
            return _DalLogs.GetBreadcrumb(id);
        }
    }
}