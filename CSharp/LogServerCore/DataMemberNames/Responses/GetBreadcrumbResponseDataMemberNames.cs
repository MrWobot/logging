using Logging_ClientFriendly.DataMemberNames.Messages;
using MessageTypes.Attributes;

namespace LogServerCore.DataMemberNames.Responses
{
    public static class GetBreadcrumbResponseDataMemberNames
    {
        [DataMemberNamesClass(typeof(BreadcrumbDataMemberNames), isArray: false)]
        public const string Breadcrumb = "b";
    }
}