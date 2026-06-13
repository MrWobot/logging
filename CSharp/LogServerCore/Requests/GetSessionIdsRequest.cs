using Core.Messages.Messages;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace LogServerCore.Requests
{
    [DataContract]
    public class GetSessionIdsRequest : TicketedMessageBase
    {
        /*
        [JsonPropertyName(GetSessionsRequestDataMemberNames.Id)]
        [JsonInclude]
        [DataMember(Name = GetSessionsRequestDataMemberNames.Id)]
        public long Id { get; protected set; }
        */public GetSessionIdsRequest() : base(MessageTypes.LogsGetSessions)
        { 
            
        }
    }
}
