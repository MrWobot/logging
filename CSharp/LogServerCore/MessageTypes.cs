using Core.DataMemberNames;
using MessageTypes.Internal;
using System.Net.NetworkInformation;

namespace LogServerCore
{
    public static class MessageTypes
    {
        public const string
        LogsGetSessions = "lgss",
        LogsGetSession = "lgs",
        LogsGetErrors = "lges",
        LogsGetError = "lge",
        LogsGetBreadcrumbs = "lgbs",
        LogsGetBreadcrumb = "lgb";
    }
}