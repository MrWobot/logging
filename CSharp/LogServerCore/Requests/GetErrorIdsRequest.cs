using Core.Messages.Messages;
using LogServerCore.DataMemberNames.Requests;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace LogServerCore.Requests
{
    [DataContract]
    public class GetErrorIdsRequest : TicketedMessageBase
    {
        [JsonPropertyName(GetErrorIdsRequestDataMemberNames.SessionId)]
        [JsonInclude]
        [DataMember(Name = GetErrorIdsRequestDataMemberNames.SessionId)]
        public long? SessionId { get; protected set; }
        public GetErrorIdsRequest() : base(MessageTypes.LogsGetErrors)
        { 
            
        }
    }
}
