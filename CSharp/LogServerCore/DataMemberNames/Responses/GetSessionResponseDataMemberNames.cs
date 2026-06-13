using Logging_ClientFriendly.DataMemberNames.Messages;
using MessageTypes.Attributes;

namespace LogServerCore.DataMemberNames.Responses
{
    public static class GetSessionResponseDataMemberNames
    {
        [DataMemberNamesClass(typeof(LoggedSessionDataMemberNames), isArray: false)]
        public const string Session = "s";
    }
}