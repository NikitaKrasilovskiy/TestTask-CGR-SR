using System;

namespace Cgrsr.TestTask.Networking
{
    public interface INetworkMessageRouter
    {
        event Action<int, string> ClientSubscribed;

        void RegisterClientHandlers();
        void RegisterServerHandlers();
        void SubscribeClient<T>(Action<T> handler) where T : struct;
        void SendToSubscribed<T>(T message) where T : struct;
        void SendToConnection<T>(int connectionId, T message) where T : struct;
        bool IsSubscribed<T>(int connectionId) where T : struct;
    }
}
