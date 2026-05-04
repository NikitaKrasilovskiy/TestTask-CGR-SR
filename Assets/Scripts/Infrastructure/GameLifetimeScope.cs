using Cgrsr.TestTask.Demo;
using Cgrsr.TestTask.Networking;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Cgrsr.TestTask.Infrastructure
{
    public sealed class GameLifetimeScope : LifetimeScope
    {
        [SerializeField] private DemoNetworkManager networkManager;
        [SerializeField] private ClientMessageSubscriber clientMessageSubscriber;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<INetworkMessageRouter, MirrorNetworkMessageRouter>(Lifetime.Singleton);
            builder.RegisterComponent(networkManager);
            builder.RegisterComponent(clientMessageSubscriber);
        }
    }
}
