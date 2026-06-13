using Core.Messages.Messages;
using LogServerCore.DataMemberNames.Requests;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace LogServerCore.Requests
{
    [DataContract]
    public class GetSessionRequest : TicketedTokenedMessageBase
    {
        [JsonPropertyName(GetSessionRequestDataMemberNames.Id)]
        [JsonInclude]
        [DataMember(Name = GetSessionRequestDataMemberNames.Id)]
        public long Id { get; protected set; }
        public GetSessionRequest() : base(MessageTypes.LogsGetSession)
        { 
            
        }
    }
}
