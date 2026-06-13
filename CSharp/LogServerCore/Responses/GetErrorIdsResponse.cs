
using Core.Messages.Responses;
using LogServerCore.DataMemberNames.Responses;
using System.Net.Sockets;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace LogServerCore.Responses
{
    [DataContract]
    public class GetErrorIdsResponse : TicketedResponseMessageBase
    {
        [JsonPropertyName(GetErrorIdsResponseDataMemberNames.ErrorIds)]
        [JsonInclude]
        [DataMember(Name = GetErrorIdsResponseDataMemberNames.ErrorIds)]
        public long[] ErrorIds { get;  protected set; }
        public GetErrorIdsResponse(long[] loggedErrorIds, long ticket):base(ticket) {
            ErrorIds = loggedErrorIds;
        }
        protected GetErrorIdsResponse() : base(0) { }
    }
}
