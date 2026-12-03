using System;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace HoraAventura
{
    [Flags]
    public enum RegionalSeal : byte
    {
        None = 0, Dulce = 1, Helado = 2, Fuego = 4, Nocheosfera = 8,
        All = Dulce | Helado | Fuego | Nocheosfera
    }

    public sealed class RealmFrontierGate : WorldInteractable
    {
        [SerializeField] private string frontier;
        [SerializeField] private RegionalSeal required;
        [SerializeField] private bool requireAll;
        [SerializeField] private Collider wall;
        [SerializeField] private Renderer field;
        [SerializeField] private NavMeshObstacle obstacle;
        [SerializeField] private NavMeshLink[] crossing;
        [SerializeField] private Animator[] guards;

        private static readonly int Block = Animator.StringToHash("Base Layer.FG_BlockPassage");
        private static readonly int Open = Animator.StringToHash("Base Layer.FG_OpenPassage");
        private QuestCampaign campaign;
        public bool IsOpen { get; private set; }
        internal RegionalSeal RequiredSeal => required;
        public override bool CanInteract => !IsOpen;
        public override string InteractionLabel => frontier + " · Completa el acto regional y purifica a su jefe";

        private void Start()
        {
            campaign = QuestCampaign.Current;
            campaign.Changed += Refresh;
            Apply(campaign.HasRegionalSeal(required, requireAll), true);
        }

        private void OnDestroy()
        {
            if (campaign != null) campaign.Changed -= Refresh;
        }

        private void Refresh() => Apply(campaign.HasRegionalSeal(required, requireAll), false);

        private void Apply(bool open, bool first)
        {
            if (!first && open == IsOpen) return;
            IsOpen = open;
            wall.enabled = field.enabled = obstacle.enabled = !open;
            foreach (var link in crossing) link.enabled = open;
            foreach (var guard in guards)
                guard.Play(open ? Open : Block, 0, first && open ? 1f : 0f);
        }

        public override void Interact(GameObject actor) { }
    }
}
