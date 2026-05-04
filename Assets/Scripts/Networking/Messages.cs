using Mirror;

namespace Cgrsr.TestTask.Networking
{
    public struct SubscriptionRequestMessage : NetworkMessage
    {
        public string MessageType;
    }

    public struct RoutedNetworkMessage : NetworkMessage
    {
        public string MessageType;
        public string JsonPayload;
    }

    public struct HelloMessage
    {
        public string Text;
    }
}
