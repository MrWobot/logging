
using Core.Messages.Responses;
using Logging_ClientFriendly.Messages;
using LogServer;
using LogServerCore.DataMemberNames.Responses;
using System.Net.Sockets;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace LogServerCore.Responses
{
    [DataContract]
    public class GetSessionResponse : TicketedResponseMessageBase
    {
        [JsonPropertyName(GetSessionResponseDataMemberNames.Session)]
        [JsonInclude]
        [DataMember(Name = GetSessionResponseDataMemberNames.Session)]
        public LoggedSession Session { get;  protected set; }
        public GetSessionResponse(LoggedSession loggedSession, long ticket):base(ticket) {
            Session = loggedSession;
        }
        protected GetSessionResponse() : base(0) { }
    }
}
