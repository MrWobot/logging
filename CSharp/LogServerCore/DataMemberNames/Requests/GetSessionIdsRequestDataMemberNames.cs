using MessageTypes.Attributes;
namespace LogServerCore.DataMemberNames.Requests
{
    [MessageType(MessageTypes.LogsGetSessions)]
    public static class GetSessionIdsRequestDataMemberNames
    {
        public const string SessionIds = "s";
    }
}