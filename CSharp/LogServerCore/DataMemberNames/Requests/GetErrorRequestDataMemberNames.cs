using MessageTypes.Attributes;
namespace LogServerCore.DataMemberNames.Requests
{
    [MessageType(MessageTypes.LogsGetError)]
    public static class GetErrorRequestDataMemberNames
    {
        public const string Id = "i";
    }
}