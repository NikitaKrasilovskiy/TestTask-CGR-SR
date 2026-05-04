using System;
using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace Cgrsr.TestTask.Networking
{
    public sealed class MirrorNetworkMessageRouter : INetworkMessageRouter
    {
        public event Action<int, string> ClientSubscribed;

        private readonly Dictionary<int, HashSet<string>> _subscriptionsByConnection = new Dictionary<int, HashSet<string>>();
        private readonly Dictionary<string, Delegate> _clientHandlers = new Dictionary<string, Delegate>();

        public void RegisterClientHandlers()
        {
            NetworkClient.RegisterHandler<RoutedNetworkMessage>(OnRoutedNetworkMessage);
        }

        public void RegisterServerHandlers()
        {
            NetworkServer.RegisterHandler<SubscriptionRequestMessage>(OnSubscriptionRequest);
        }

        public void SubscribeClient<T>(Action<T> handler) where T : struct
        {
            string messageType = GetMessageType<T>();
            _clientHandlers[messageType] = handler;

            if (!NetworkClient.isConnected)
            {
                Debug.LogWarning("Client is not connected yet. Subscription request was not sent.");
                return;
            }

            NetworkClient.Send(new SubscriptionRequestMessage
            {
                MessageType = messageType
            });
        }

        public void SendToSubscribed<T>(T message) where T : struct
        {
            string messageType = GetMessageType<T>();
            RoutedNetworkMessage routedMessage = CreateRoutedMessage(messageType, message);

            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
            {
                if (connection == null)
                {
                    continue;
                }

                if (HasSubscription(connection.connectionId, messageType))
                {
                    connection.Send(routedMessage);
                }
            }
        }

        public void SendToConnection<T>(int connectionId, T message) where T : struct
        {
            NetworkConnectionToClient connection;
            if (!NetworkServer.connections.TryGetValue(connectionId, out connection) || connection == null)
            {
                Debug.LogWarning($"Connection {connectionId} not found.");
                return;
            }

            string messageType = GetMessageType<T>();
            if (!HasSubscription(connectionId, messageType))
            {
                Debug.Log($"Connection {connectionId} is not subscribed to {messageType}.");
                return;
            }

            connection.Send(CreateRoutedMessage(messageType, message));
        }

        public bool IsSubscribed<T>(int connectionId) where T : struct
        {
            return HasSubscription(connectionId, GetMessageType<T>());
        }

        private void OnSubscriptionRequest(NetworkConnectionToClient connection, SubscriptionRequestMessage message)
        {
            HashSet<string> subscriptions;
            if (!_subscriptionsByConnection.TryGetValue(connection.connectionId, out subscriptions))
            {
                subscriptions = new HashSet<string>();
                _subscriptionsByConnection.Add(connection.connectionId, subscriptions);
            }

            subscriptions.Add(message.MessageType);
            Debug.Log($"Client {connection.connectionId} subscribed to {message.MessageType}");
            ClientSubscribed?.Invoke(connection.connectionId, message.MessageType);
        }

        private void OnRoutedNetworkMessage(RoutedNetworkMessage message)
        {
            Delegate handler;
            if (!_clientHandlers.TryGetValue(message.MessageType, out handler))
            {
                Debug.LogWarning($"No local handler for routed message {message.MessageType}");
                return;
            }

            Type payloadType = Type.GetType(message.MessageType);
            if (payloadType == null)
            {
                Debug.LogWarning($"Unable to resolve payload type {message.MessageType}");
                return;
            }

            object payload = JsonUtility.FromJson(message.JsonPayload, payloadType);
            handler.DynamicInvoke(payload);
        }

        private static RoutedNetworkMessage CreateRoutedMessage<T>(string messageType, T message) where T : struct
        {
            return new RoutedNetworkMessage
            {
                MessageType = messageType,
                JsonPayload = JsonUtility.ToJson(message)
            };
        }

        private bool HasSubscription(int connectionId, string messageType)
        {
            HashSet<string> subscriptions;
            return _subscriptionsByConnection.TryGetValue(connectionId, out subscriptions) && subscriptions.Contains(messageType);
        }

        private static string GetMessageType<T>() where T : struct
        {
            return typeof(T).AssemblyQualifiedName;
        }
    }
}
