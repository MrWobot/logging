using Logging_ClientFriendly.DataMemberNames.Messages;
using MessageTypes.Attributes;

namespace LogServerCore.DataMemberNames.Responses
{
    public static class GetErrorResponseDataMemberNames
    {
        [DataMemberNamesClass(typeof(LoggedErrorDataMemberNames), isArray: false)]
        public const string Error = "e";
    }
}