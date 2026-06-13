using MessageTypes.Attributes;
namespace LogServerCore.DataMemberNames.Requests
{
    [MessageType(MessageTypes.LogsGetSession)]
    public static class GetSessionRequestDataMemberNames
    {
        public const string Id = "i";
    }
}