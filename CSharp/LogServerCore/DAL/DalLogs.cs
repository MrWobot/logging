using Core.Exceptions;
using DependencyManagement;
using Core.FileSystem;
using Logging;
using Logging_ClientFriendly.Messages;
using Database;
using Microsoft.Data.Sqlite;
using Initialization.Exceptions;
namespace LogServerCore.DAL
{
    public class DalLogs
    {
        private static DalLogs? _Instance;
        public static DalLogs Instance
        {
            get
            {
                if (_Instance == null)
                    throw new NotInitializedException(nameof(DalLogs));
                return _Instance;
            }
        }
        public static DalLogs Initialize()
        {
            if (_Instance != null)
                throw new AlreadyInitializedException(nameof(DalLogs));
            _Instance = new DalLogs();
            return _Instance;
        }
        private const int MAX_N_CONNECTIONS = 4;
        /*
            _BreadcrumbsKeyValuePairDatabase.Write(identifier, breadcrumb);
            _BreadcrumbIdentifiers.Append(identifier);
            _MapBreadcrumbTypeIdToBreadcrumbs.Append(breadcrumb.TypeId, identifier, out long ignore);
            _MapBreadcrumbValueHashToBreadcrumbs.Append(breadcrumb.ValueHash, identifier, out ignore);
            _MapSessionToBreadcrumbs.Append(breadcrumb.SessionId, identifier, out ignore);
        
         
            _SessionsKeyValuePairDatabase.Write(identifier, loggedSession);
            _SessionIdentifiers.Append(identifier);
            _MapPlatformToSession.Append(loggedSession.Platform == null ? 0 : (int)loggedSession.Platform, identifier, out long ignore);
            int browser = (int)loggedSession.BrowserEnum;
            _MapBrowserToSession.Append(browser, identifier, out ignore);
         */
        private const string
            CREATE_COMMAND =
                "CREATE TABLE IF NOT EXISTS tblErrors(" +
                    "id INTEGER NOT NULL, sessionId INTEGER, atClientUTC INTEGER, " +
                    "atServerUTC INTEGER, stack text, stackHash, message text, " +
                    "messageHash INTEGER, platform SMALL, browser text, nodeId INTEGER);" +
                "CREATE INDEX IF NOT EXISTS ix_tblErrors_id ON tblErrors(id);" +
                "CREATE INDEX IF NOT EXISTS ix_tblErrors_stackHash ON tblErrors(stackHash);" +
                "CREATE INDEX IF NOT EXISTS ix_tblErrors_messageHash ON tblErrors(messageHash);" +
                "CREATE INDEX IF NOT EXISTS ix_tblErrors_platform ON tblErrors(platform);" +
                "CREATE INDEX IF NOT EXISTS ix_tblErrors_browser ON tblErrors(browser);" +
                "CREATE INDEX IF NOT EXISTS ix_tblErrors_sessionId ON tblErrors(sessionId);" +

                "CREATE TABLE IF NOT EXISTS tblSessions(id INTEGER, atClientUTC INTEGER, " +
                    "url TEXT, atServerUTC INTEGER, platform SMALL, project SMALL, " +
                    "browser SMALL, nodeId INTEGER);" +
                "CREATE INDEX IF NOT EXISTS ix_tblSessions_id ON tblSessions(id);" +
                "CREATE INDEX IF NOT EXISTS ix_tblSessions_platform ON tblSessions(platform);" +
                "CREATE INDEX IF NOT EXISTS ix_tblSessions_browser ON tblSessions(browser);" +


                "CREATE TABLE IF NOT EXISTS tblBreadcrumbs(id INTEGER, " +
                    "sessionId INTEGER, atClientUTC INTEGER, typeId SMALL, description TEXT, value TEXT, " +
                    "valueHash INTEGER, atServerUTC INTEGER, breadcrumbType SMALL);" +
                "CREATE INDEX IF NOT EXISTS ix_tblBreadcrumbs_id ON tblBreadcrumbs(id);" +
                "CREATE INDEX IF NOT EXISTS ix_tblBreadcrumbs_typeId ON tblBreadcrumbs(typeId);" +
                "CREATE INDEX IF NOT EXISTS ix_tblBreadcrumbs_valueHash ON tblBreadcrumbs(valueHash);" +
                "CREATE INDEX IF NOT EXISTS ix_tblBreadcrumbs_sessionId ON tblBreadcrumbs(sessionId);",
            LOG_ERROR = "INSERT INTO tblErrors(id, sessionId, atClientUTC, atServerUTC, stack," +
                "stackHash, message, messageHash, platform, browser, nodeId) " +
                "VALUES(@id, @sessionId, @atClientUTC, @atServerUTC, @stack, " +
                "@stackHash, @message, @messageHash, @platform, @browser, @nodeId);",
            LOG_SESSION= "INSERT INTO tblSessions(id, atClientUTC, url, atServerUTC, platform," +
                "project, browser, nodeId) " +
                "VALUES(@id, @atClientUTC, @url, @atServerUTC, @platform, " +
                    "@project, @browser, @nodeId);",
            LOG_BREADCRUMB = "INSERT INTO tblBreadcrumbs(id, sessionId, atClientUTC, " +
                "atServerUTC, value, valueHash, breadcrumbType, typeId, description) " +
                "VALUES(@id, @sessionId, @atClientUTC, " +
                "@atServerUTC, @value, @valueHash, @breadcrumbType, @typeId, @description);",
            GET_ERROR_IDS = "SELECT id FROM tblErrors ORDER BY id DESC LIMIT @maxNEntries",
            GET_SESSION_IDS = "SELECT id FROM tblSessions ORDER BY id DESC LIMIT @maxNEntries",
            GET_BREADCRUMB_IDS = "SELECT id FROM tblBreadcrumbs ORDER BY id DESC LIMIT @maxNEntries",
            GET_ERROR_IDS_FOR_SESSION = "SELECT id FROM tblErrors WHERE sessionId = @sessionId ORDER BY id DESC",
            GET_ERROR = "SELECT id, sessionId, atClientUTC, stack, message, platform, browser, " +
                "nodeId FROM tblErrors WHERE sessionId = @sessionId ORDER BY id DESC",
            GET_SESSION = "id, atClientUTC, platform, browser, project, url, nodeId FROM tblSessions WHERE id = @id",
            GET_BREADCRUMB= "id, sessionId, atClientUTC, typeId, description, valueHash FROM tblBreadcrumbs WHERE id = @id";

        

        private LocalSQLite _LocalSQLite;
        private DalLogs()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DependencyManager.GetString(DependencyNames.LogsSQLiteFilePath)));
            _LocalSQLite = new LocalSQLite(
                DependencyManager.GetString(DependencyNames.LogsSQLiteFilePath),
                true,
                4);
            Prepare(_LocalSQLite);
        }
        public void Log(LoggedError loggedError)
        {
            _LocalSQLite.UsingConnectionForWrite(connection => {
                using (var transaction = connection.BeginTransaction())
                {
                 
                    using (SqliteCommand command = new SqliteCommand(
                        LOG_ERROR, connection, transaction))
                    {
                        command.Parameters.Add(new SqliteParameter("@id", loggedError.Id));
                        command.Parameters.Add(new SqliteParameter("@sessionId", HandleNull(loggedError.SessionId)));
                        command.Parameters.Add(new SqliteParameter("@atClientUTC", HandleNull(loggedError.AtClientUTC)));
                        command.Parameters.Add(new SqliteParameter("@atServerUTC", HandleNull(loggedError.AtServerUTC)));
                        command.Parameters.Add(new SqliteParameter("@stack", HandleNull(loggedError.Stack)));
                        command.Parameters.Add(new SqliteParameter("@stackHash", loggedError.StackHash));
                        command.Parameters.Add(new SqliteParameter("@message", HandleNull(loggedError.Message)));
                        command.Parameters.Add(new SqliteParameter("@messageHash", loggedError.MessageHash));
                        command.Parameters.Add(new SqliteParameter("@platform", HandleNull(loggedError.Platform)));
                        command.Parameters.Add(new SqliteParameter("@browser", HandleNull(loggedError.Browser)));
                        command.Parameters.Add(new SqliteParameter("@nodeId", HandleNull(loggedError.NodeId)));
                        command.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
            });
        }
        public void Log(LoggedSession loggedSession)
        {
            _LocalSQLite.UsingConnectionForWrite(connection => {
                using (var transaction = connection.BeginTransaction())
                {

                    using (SqliteCommand command = new SqliteCommand(
                        LOG_SESSION, connection, transaction))
                    {
                        command.Parameters.Add(new SqliteParameter("@id", loggedSession.Id));
                        command.Parameters.Add(new SqliteParameter("@atClientUTC", loggedSession.AtClientUTC));
                        command.Parameters.Add(new SqliteParameter("@url", HandleNull(loggedSession.Url)));
                        command.Parameters.Add(new SqliteParameter("@atServerUTC", loggedSession.AtServerUTC));
                        command.Parameters.Add(new SqliteParameter("@platform", HandleNull(loggedSession.Platform)));
                        command.Parameters.Add(new SqliteParameter("@project", HandleNull(loggedSession.Project)));
                        command.Parameters.Add(new SqliteParameter("@browsser", HandleNull(loggedSession.Browser)));
                        command.Parameters.Add(new SqliteParameter("@nodeId", HandleNull(loggedSession.NodeId)));
                        command.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
            });
        }
        public void Log(Breadcrumb breadcrumb)
        {
            _LocalSQLite.UsingConnectionForWrite(connection => {
                using (var transaction = connection.BeginTransaction())
                {

                    using (SqliteCommand command = new SqliteCommand(
                        LOG_BREADCRUMB, connection, transaction))
                    {
                        command.Parameters.Add(new SqliteParameter("@id", breadcrumb.Id));
                        command.Parameters.Add(new SqliteParameter("@atClientUTC", breadcrumb.AtClientUTC));
                        command.Parameters.Add(new SqliteParameter("@description", HandleNull(breadcrumb.Description)));
                        command.Parameters.Add(new SqliteParameter("@valueHash", breadcrumb.ValueHash));
                        command.Parameters.Add(new SqliteParameter("@atServerUTC", breadcrumb.AtServerUTC));
                        command.Parameters.Add(new SqliteParameter("@breadcrumbType", breadcrumb.BreadcrumbType));
                        command.Parameters.Add(new SqliteParameter("@sessionId", breadcrumb.SessionId));
                        command.Parameters.Add(new SqliteParameter("@typeId", breadcrumb.TypeId));
                        command.Parameters.Add(new SqliteParameter("@value", HandleNull(breadcrumb.Value)));
                        command.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
            });
        }
        private object HandleNull<TValue>(TValue value){
            if (value == null)
                return DBNull.Value;
            return value;
        }
        public long[] GetErrorIds(int nEntries)
        {
            return _LocalSQLite.UsingConnection(connection => {
                using (SqliteCommand command = new SqliteCommand(
                    GET_ERROR_IDS, connection))
                {
                    command.Parameters.Add(new SqliteParameter("@nEntries", nEntries));
                    return ReadLongs(command);
                }
            });
        }
        public long[] GetErrorIdsForSession(long sessionId)
        {
            return _LocalSQLite.UsingConnection(connection => {
                using (SqliteCommand command = new SqliteCommand(
                    GET_ERROR_IDS_FOR_SESSION, connection))
                {
                    command.Parameters.Add(new SqliteParameter("@sessionId", sessionId));
                    return ReadLongs(command);
                }
            });
        }
        public LoggedError GetError(long id)
        {
            return _LocalSQLite.UsingConnection(connection => {
                using (SqliteCommand command = new SqliteCommand(
                    GET_ERROR, connection))
                {
                    command.Parameters.Add(new SqliteParameter("@id", id));
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new LoggedError(
                                reader.GetInt64(0),
                                reader.GetInt64(1),
                                reader.GetInt64(2),
                                reader.GetString(3),
                                reader.GetString(4),
                                (Core.Enums.Platform)reader.GetInt32(5),
                                reader.GetString(6),
                                reader.GetInt32(7)
                            );
                        }
                        return null;
                    }
                }
            });
        }
        public long[] GetSessionIds(int nEntries)
        {
            return _LocalSQLite.UsingConnection(connection => {
                using (SqliteCommand command = new SqliteCommand(
                    GET_SESSION_IDS, connection))
                {
                    command.Parameters.Add(new SqliteParameter("@nEntries", nEntries));
                    return ReadLongs(command);
                }
            });
        }
        public LoggedSession GetSession(long id)
        {
            return _LocalSQLite.UsingConnection(connection => {
                using (SqliteCommand command = new SqliteCommand(
                    GET_SESSION, connection))
                {
                    command.Parameters.Add(new SqliteParameter("@id", id));
                    using (var reader = command.ExecuteReader()) {
                        if (reader.Read()) {
                            return new LoggedSession(
                                reader.GetInt64(0),
                                reader.GetInt64(1),
                                (Core.Enums.Platform)reader.GetInt32(2),
                                reader.GetString(3),
                                (Core.Enums.Project)reader.GetInt32(4),
                                reader.GetString(5),
                                reader.GetInt32(6)
                            );
                        }
                        return null;
                    }
                }
            });
        }
        public long[] GetBreadcrumbIdsForSession(long nEntries)
        {
            return _LocalSQLite.UsingConnection(connection => {
                using (SqliteCommand command = new SqliteCommand(
                    GET_BREADCRUMB_IDS, connection))
                {
                    command.Parameters.Add(new SqliteParameter("@nEntries", nEntries));
                    return ReadLongs(command);
                }
            });
        }
        public Breadcrumb GetBreadcrumb(long id)
        {
            return _LocalSQLite.UsingConnection(connection => {
                using (SqliteCommand command = new SqliteCommand(
                    GET_BREADCRUMB, connection))
                {
                    command.Parameters.Add(new SqliteParameter("@id", id));
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Breadcrumb(
                                reader.GetInt64(0),
                                reader.GetInt64(1),
                                reader.GetInt64(2),
                                (Core.Enums.BreadcrumbType)reader.GetInt32(3),
                                reader.GetString(4),
                                reader.GetString(5)
                            );
                        }
                        return null;
                    }
                }
            });
        }
        private long[] ReadLongs(SqliteCommand command) {
            List<long> longs = new List<long>();
            using (var reader = command.ExecuteReader()) {
                while (reader.Read()) {
                    long value = reader.GetInt64(0);
                    longs.Add(value);
                }
            }
            return longs.ToArray();
        }
        public void Prepare(LocalSQLite shard)
        {
            shard.UsingConnectionForWrite(connection =>
            {
                using (var transaction = connection.BeginTransaction())
                {
                    using (SqliteCommand command = new SqliteCommand(CREATE_COMMAND,
                        connection, transaction))
                    {
                        command.ExecuteNonQuery();
                        transaction.Commit();
                    }
                }
            });
        }
    }
}