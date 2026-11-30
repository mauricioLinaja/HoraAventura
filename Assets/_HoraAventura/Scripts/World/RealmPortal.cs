using UnityEngine;
using UnityEngine.SceneManagement;

namespace HoraAventura
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class RealmPortal : WorldInteractable
    {
        [SerializeField] private string destinationScene;
        [SerializeField] private string destinationName;

        private static AsyncOperation loading;

        public string DestinationScene => destinationScene;
        public string DestinationName => destinationName;
        public override string InteractionLabel => $"Viajar a {destinationName}";

        private void OnTriggerEnter(Collider other) => Interact(other.transform.root.gameObject);

        public override void Interact(GameObject actor)
        {
            if (!RealmSession.HasAuthority) return;
            if (RealmSession.InRoom)
            {
                RealmSession.Current.Travel(actor, this);
                return;
            }
            if ((loading != null && !loading.isDone) || !actor.CompareTag("Player"))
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
