using MessageTypes.Attributes;
namespace LogServerCore.DataMemberNames.Requests
{
    [MessageType(MessageTypes.LogsGetBreadcrumbs)]
    public static class GetBreadcrumbIdsRequestDataMemberNames
    {
        public const string SessionId = "s";
    }
}