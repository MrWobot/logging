using Core.Messages.Messages;
using LogServerCore.DataMemberNames.Requests;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace LogServerCore.Requests
{
    [DataContract]
    public class GetErrorRequest : TicketedMessageBase
    {
        [JsonPropertyName(GetErrorRequestDataMemberNames.Id)]
        [JsonInclude]
        [DataMember(Name = GetErrorRequestDataMemberNames.Id)]
        public long Id { get; protected set; }
        public GetErrorRequest() : base(MessageTypes.LogsGetError)
        { 
            
        }
    }
}
