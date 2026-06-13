
using Core.Messages.Responses;
using LogServerCore.DataMemberNames.Responses;
using System.Net.Sockets;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace LogServerCore.Responses
{
    [DataContract]
    public class GetBreadcrumbIdsResponse : TicketedResponseMessageBase
    {
        [JsonPropertyName(GetBreadcrumbIdsResponseDataMemberNames.BreadcrumbIds)]
        [JsonInclude]
        [DataMember(Name = GetBreadcrumbIdsResponseDataMemberNames.BreadcrumbIds)]
        public long[] BreadcrumbIds { get;  protected set; }
        public GetBreadcrumbIdsResponse(long[] breadcrumbIds, long ticket):base(ticket) {
            BreadcrumbIds = breadcrumbIds;
        }
        protected GetBreadcrumbIdsResponse() : base(0) { }
    }
}
