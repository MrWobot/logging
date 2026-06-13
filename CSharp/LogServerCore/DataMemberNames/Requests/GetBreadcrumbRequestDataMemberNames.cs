using MessageTypes.Attributes;
namespace LogServerCore.DataMemberNames.Requests
{
    [MessageType(MessageTypes.LogsGetBreadcrumb)]
    public static class GetBreadcrumbRequestDataMemberNames
    {
        public const string Id = "i";
    }
}