using Core.Messages.Messages;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using LogServerCore.DataMemberNames.Requests;
namespace LogServerCore.Requests
{
    [DataContract]
    public class GetBreadcrumbRequest : TicketedMessageBase
    {
        [JsonPropertyName(GetBreadcrumbRequestDataMemberNames.Id)]
        [JsonInclude]
        [DataMember(Name = GetBreadcrumbRequestDataMemberNames.Id)]
        public long Id { get; protected set; }
        public GetBreadcrumbRequest() : base(MessageTypes.LogsGetBreadcrumb)
        { 
            
        }
    }
}
