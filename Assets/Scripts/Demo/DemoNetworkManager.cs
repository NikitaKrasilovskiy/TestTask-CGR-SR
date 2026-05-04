using Cgrsr.TestTask.Networking;
using Mirror;
using UnityEngine;
using VContainer;

namespace Cgrsr.TestTask.Demo
{
    public sealed class DemoNetworkManager : NetworkManager
    {
        private INetworkMessageRouter _messageRouter;
        private bool _serverHandlersRegistered;

        [Inject]
        public void Construct(INetworkMessageRouter messageRouter)
        {
            _messageRouter = messageRouter;
        }

        public override void OnStartServer()
        {
            base.OnStartServer();

            if (_serverHandlersRegistered)
            {
                return;
            }

            _messageRouter.RegisterServerHandlers();
            _messageRouter.ClientSubscribed += OnClientSubscribed;
            _serverHandlersRegistered = true;
        }

        public override void OnServerConnect(NetworkConnectionToClient conn)
        {
            base.OnServerConnect(conn);
            Debug.Log($"Client connected: {conn.connectionId}");
        }

        public override void OnClientConnect()
        {
            base.OnClientConnect();
            Debug.Log("Client connected to server.");
        }

        public override void OnStopServer()
        {
            if (_messageRouter != null)
            {
                _messageRouter.ClientSubscribed -= OnClientSubscribed;
            }

            _serverHandlersRegistered = false;
            base.OnStopServer();
        }

        public void SendHelloToAllSubscribedClients()
        {
            if (!NetworkServer.active)
            {
                Debug.LogWarning("Server is not active.");
                return;
            }

            _messageRouter.SendToSubscribed(new HelloMessage
            {
                Text = "Hello Client!"
            });
        }

        private void OnClientSubscribed(int connectionId, string messageType)
        {
            if (messageType != typeof(HelloMessage).AssemblyQualifiedName)
            {
                return;
            }

            _messageRouter.SendToConnection(connectionId, new HelloMessage
            {
                Text = "Hello Client!"
            });
        }
    }
}
