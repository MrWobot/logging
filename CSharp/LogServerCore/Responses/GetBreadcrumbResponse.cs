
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
    public class GetBreadcrumbResponse : TicketedResponseMessageBase
    {
        [JsonPropertyName(GetBreadcrumbResponseDataMemberNames.Breadcrumb)]
        [JsonInclude]
        [DataMember(Name = GetBreadcrumbResponseDataMemberNames.Breadcrumb)]
        public Breadcrumb Breadcrumb{ get;  protected set; }
        public GetBreadcrumbResponse(Breadcrumb breadcrumb, long ticket):base(ticket) {
            Breadcrumb = breadcrumb;
        }
        protected GetBreadcrumbResponse() : base(0) { }
    }
}
