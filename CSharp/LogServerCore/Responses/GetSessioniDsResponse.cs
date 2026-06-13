
using Core.Messages.Responses;
using LogServerCore.DataMemberNames.Responses;
using System.Net.Sockets;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace LogServerCore.Responses
{
    [DataContract]
    public class GetSessioniDsResponse : TicketedResponseMessageBase
    {
        [JsonPropertyName(GetSessionIdsResponseDataMemberNames.SessionIds)]
        [JsonInclude]
        [DataMember(Name = GetSessionIdsResponseDataMemberNames.SessionIds)]
        public long[] SessionIds { get;  protected set; }
        public GetSessioniDsResponse(long[] loggedSessionIds, long ticket):base(ticket) {
            SessionIds = loggedSessionIds;
        }
        protected GetSessioniDsResponse() : base(0) { }
    }
}
