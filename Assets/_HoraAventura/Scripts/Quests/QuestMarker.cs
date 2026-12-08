using UnityEngine;

namespace HoraAventura
{
    [RequireComponent(typeof(SphereCollider))]
    public sealed class QuestMarker : WorldInteractable
    {
        [SerializeField] private string markerId;
        [SerializeField] private string prompt;
        [SerializeField] private Renderer indicator;
        [SerializeField] private GameObject prop;
        public string MarkerId => markerId;
        public override bool CanInteract => QuestCampaign.Current.CanExplore(markerId);
        public override string InteractionLabel => prompt;

        private void OnEnable()
        {
            QuestCampaign.Current.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => QuestCampaign.Current.Changed -= Refresh;
        private void Refresh()
        {
            if (prop) prop.SetActive(CanInteract);
            else if (indicator) indicator.enabled = CanInteract;
        }

        public override void Interact(GameObject actor)
        {
            if (!RealmSession.HasAuthority || !CanInteract || !actor.TryGetComponent<PlayerCombat>(out var player) || !player.Health ||
                player.Health.Depleted || (actor.transform.position - transform.position).sqrMagnitude > 4.6f * 4.6f) return;
            QuestCampaign.Current.Record(QuestEvent.Explore, markerId);
        }
    }
}
