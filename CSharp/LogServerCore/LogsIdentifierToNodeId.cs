using Core.Ids;

namespace LogServer
{
    public class LogsIdentifierToNodeId : IIdentifierToNodeId<long>
    {
        public int[] AllNodesIds => new int[] { Nodes.Nodes.Instance.MyId };

        public int GetNodeIdFromIdentifier(long identifier)
        {
            return Nodes.Nodes.Instance.MyId;
        }
    }
}
