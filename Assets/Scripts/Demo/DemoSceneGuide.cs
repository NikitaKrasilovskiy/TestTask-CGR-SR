using UnityEngine;

namespace Cgrsr.TestTask.Demo
{
    public sealed class DemoSceneGuide : MonoBehaviour
    {
        [SerializeField] private DemoNetworkManager networkManager;
        [SerializeField] private ClientMessageSubscriber clientSubscriber;

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(10, 10, 260, 220), GUI.skin.box);

            if (GUILayout.Button("Start Host", GUILayout.Height(40)))
            {
                networkManager.StartHost();
            }

            if (GUILayout.Button("Start Client", GUILayout.Height(40)))
            {
                networkManager.StartClient();
            }

            if (GUILayout.Button("Subscribe To Hello", GUILayout.Height(40)))
            {
                clientSubscriber.SubscribeToHello();
            }

            if (GUILayout.Button("Send Hello From Server", GUILayout.Height(40)))
            {
                networkManager.SendHelloToAllSubscribedClients();
            }

            GUILayout.EndArea();
        }
    }
}
