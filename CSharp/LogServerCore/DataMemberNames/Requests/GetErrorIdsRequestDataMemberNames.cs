using MessageTypes.Attributes;
namespace LogServerCore.DataMemberNames.Requests
{
    [MessageType(MessageTypes.LogsGetErrors)]
    public static class GetErrorIdsRequestDataMemberNames
    {
        public const string SessionId = "s";
    }
}