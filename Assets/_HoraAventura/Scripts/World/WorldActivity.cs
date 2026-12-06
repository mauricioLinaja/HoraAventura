using System;
using UnityEngine;

namespace HoraAventura
{
    public sealed class WorldActivity : WorldInteractable
    {
        public enum Kind { Fragment, Chest, Beacon, Puzzle, Trial, Relic }
        [SerializeField] private Kind kind;
        [SerializeField] private int index, step;
        [SerializeField] private string title;
        [SerializeField] private WorldActivity first;
        [SerializeField] private Renderer indicator;
        [SerializeField] private FracturedPropVisual prop;
        private int nextStep;
        private PlayerCombat runner;
        private float deadline, started;
        private QuestCampaign campaign;
        public Kind ActivityKind => kind;
        public int Index => index;
        internal int Step => step;
        internal int ActiveStep => first ? first.nextStep : nextStep;

        public override bool CanInteract => kind switch
        {
            Kind.Fragment => !QuestCampaign.Current.FragmentFound(index),
            Kind.Chest => !QuestCampaign.Current.ChestOpened(index),
            Kind.Puzzle => !QuestCampaign.Current.PuzzleCleared(index),
            _ => true
        };
        public override string InteractionLabel => kind == Kind.Beacon
            ? title + (QuestCampaign.Current.BeaconKnown(index) ? " · Recargar y viajar" : " · Sintonizar")
            : kind == Kind.Relic && !QuestCampaign.Current.HasRelic((OooRelic)index) ? title + " · Completa su grieta" : title;
        private void Start()
        {
            campaign = QuestCampaign.Current;
            campaign.Changed += Refresh;
            Refresh();
        }
        private void OnDestroy()
        {
            if (campaign != null) campaign.Changed -= Refresh;
        }
        private void Refresh()
        {
            if (prop)
            {
                if (kind == Kind.Chest) prop.SetOpened(!CanInteract);
                else prop.gameObject.SetActive(CanInteract);
            }
            else if (indicator) indicator.enabled = CanInteract;
        }

        public override void Interact(GameObject actor)
        {
            if (!RealmSession.HasAuthority || !CanInteract || !actor.TryGetComponent<RealmPlayer>(out var player)
                || player.Combat.Health.Depleted || Vector3.SqrMagnitude(actor.transform.position - transform.position) > 3.2f * 3.2f)
                return;
            switch (kind)
            {
                case Kind.Puzzle:
                case Kind.Trial:
                    (first ? first : this).Advance(player.Combat, step);
                    break;
                case Kind.Relic:
                    QuestCampaign.Current.ToggleRelic(player.CharacterIndex, (OooRelic)index);
                    break;
                case Kind.Beacon:
                    VisitBeacon(player);
                    break;
                default:
                    QuestCampaign.Current.CompleteActivity(kind, index);
                    break;
            }
        }

        private void Update()
        {
            if (kind != Kind.Trial || !first || !RealmSession.HasAuthority || first.nextStep != step) return;
            var actor = first.runner;
            if (actor && actor.Health && !actor.Health.Depleted &&
                (actor.transform.position-transform.position).sqrMagnitude <= 1.9f * 1.9f)
                first.Advance(actor, step);
        }

        private void Advance(PlayerCombat actor, int node)
        {
            if (Time.time > deadline || !runner || runner.Health.Depleted) nextStep = 0;
            if (node == 0)
            {
                if (nextStep != 0 && runner != actor) return;
                runner = actor;
                started = Time.time;
                deadline = started + (kind == Kind.Trial ? 42f : index == 2 ? 12f : 32f);
                nextStep = 1;
                return;
            }
            if (actor != runner) return;
            if (node != nextStep) { if (kind == Kind.Puzzle) nextStep = 0; return; }
            if (++nextStep < (kind == Kind.Trial ? 5 : 3)) return;
            float time = Time.time - started;
            QuestCampaign.Current.CompleteActivity(kind, index, time < 16 ? 3 : time < 27 ? 2 : 1);
            nextStep = 0;
        }

        private void VisitBeacon(RealmPlayer player)
        {
            var progress = QuestCampaign.Current;
            bool hasVisited = progress.BeaconKnown(index);
            if (!hasVisited) progress.CompleteActivity(kind, index);
            player.RefillSupplies();
            if (!hasVisited || !progress.HasRegionalSeal((RegionalSeal)(1 << index), true)) return;
            WorldActivity destination = null;
            int best = 4;
            foreach (var node in FindObjectsByType<WorldActivity>())
            {
                if (node.kind != Kind.Beacon || node.index == index || !progress.BeaconKnown(node.index) ||
                    !progress.HasRegionalSeal((RegionalSeal)(1 << node.index), true)) continue;
                int next = (node.index - index + 4) % 4;
                if (next >= best) continue;
                best = next;
                destination = node;
            }
            if (destination) player.TravelToBeacon(destination.transform.position + destination.transform.forward * 1.65f);
        }
    }
}
