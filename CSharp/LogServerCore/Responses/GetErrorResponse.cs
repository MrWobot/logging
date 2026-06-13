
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
    public class GetErrorResponse:TicketedResponseMessageBase
    {
        [JsonPropertyName(GetErrorResponseDataMemberNames.Error)]
        [JsonInclude]
        [DataMember(Name = GetErrorResponseDataMemberNames.Error)]
        public LoggedError Error { get;  protected set; }
        public GetErrorResponse(LoggedError loggedError, long ticket):base(ticket) {
            Error = loggedError;
        }
        protected GetErrorResponse() : base(0) { }
    }
}
