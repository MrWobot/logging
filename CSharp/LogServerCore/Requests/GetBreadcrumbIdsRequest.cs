using Core.Messages.Messages;
using LogServerCore.DataMemberNames.Requests;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace LogServerCore.Requests
{
    [DataContract]
    public class GetBreadcrumbIdsRequest : TicketedMessageBase
    {
        [JsonPropertyName(GetBreadcrumbIdsRequestDataMemberNames.SessionId)]
        [JsonInclude]
        [DataMember(Name = GetBreadcrumbIdsRequestDataMemberNames.SessionId)]
        public long SessionId { get; protected set; }
        public GetBreadcrumbIdsRequest() : base(MessageTypes.LogsGetBreadcrumbs)
        { 
            
        }
    }
}
