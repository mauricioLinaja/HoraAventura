using UnityEngine;
using UnityEngine.SceneManagement;

namespace HoraAventura
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class RealmPortal : MonoBehaviour
    {
        [SerializeField] private string destinationScene;
        [SerializeField] private string destinationName;

        private static AsyncOperation loading;

        public string DestinationScene => destinationScene;
        public string DestinationName => destinationName;

        private void OnTriggerEnter(Collider other)
        {
            if ((loading != null && !loading.isDone) || !other.transform.root.CompareTag("Player"))
                return;

            var sceneIndex = SceneUtility.GetBuildIndexByScenePath(destinationScene);
            if (sceneIndex < 0)
            {
                Debug.LogError($"No se pudo abrir el destino del portal: {destinationScene}", this);
                return;
            }

            loading = SceneManager.LoadSceneAsync(sceneIndex, LoadSceneMode.Single);
        }
    }
}
