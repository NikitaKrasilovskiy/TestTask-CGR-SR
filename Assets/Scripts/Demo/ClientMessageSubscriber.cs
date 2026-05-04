using Cgrsr.TestTask.Networking;
using UnityEngine;
using VContainer;

namespace Cgrsr.TestTask.Demo
{
    public sealed class ClientMessageSubscriber : MonoBehaviour
    {
        private INetworkMessageRouter _messageRouter;

        [Inject]
        public void Construct(INetworkMessageRouter messageRouter)
        {
            _messageRouter = messageRouter;
        }

        private void Start()
        {
            _messageRouter.RegisterClientHandlers();
        }

        public void SubscribeToHello()
        {
            _messageRouter.SubscribeClient<HelloMessage>(OnHelloMessageReceived);
            Debug.Log("Local client subscribed to HelloMessage.");
        }

        private void OnHelloMessageReceived(HelloMessage message)
        {
            Debug.Log($"Received message from server: {message.Text}");
        }
    }
}
