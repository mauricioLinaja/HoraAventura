using System.Collections.Generic;
using UnityEngine;

namespace HoraAventura
{
    [RequireComponent(typeof(PlayerMotor), typeof(CombatHealth))]
    public sealed class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private CombatProfile[] profiles;
        [SerializeField] private CombatEffects effects;
        [SerializeField] private LayerMask targetMask;
        [SerializeField] private LayerMask walls = 1;
        private static readonly int Hit = Animator.StringToHash("Base Layer.Hurt");
        private static readonly int Down = Animator.StringToHash("Base Layer.Down");
        private static readonly int Fall = Animator.StringToHash("Base Layer.DownedStart");
        private static readonly int DownIdle = Animator.StringToHash("Base Layer.DownedIdle");
        private static readonly int Revive = Animator.StringToHash("Base Layer.Revive");
        private static readonly int Victory = Animator.StringToHash("Base Layer.Victory");
        private float downedUntil, downedLoopAt, shieldUntil;
        private string gesture = "";
        public bool IsDowned => downedUntil > 0f || replicaDowned;
        private bool replicaDowned;
        private readonly float[] readyAt = new float[4];
        private readonly HashSet<CombatTarget> hitTargets = new HashSet<CombatTarget>();
        private static readonly List<PlayerCombat> activePlayers = new List<PlayerCombat>(5);
        private Collider[] strikeHits = new Collider[16];
        public static IReadOnlyList<PlayerCombat> ActivePlayers => activePlayers;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ClearPlayers() => activePlayers.Clear();

        private void OnEnable() => activePlayers.Add(this);
        private void OnDisable() => activePlayers.Remove(this);

        private PlayerMotor motor;
        private RealmPlayer hero;
        private int identity;
        internal float UltimateCharge(float ultimateRemaining)
        {
            var settings = profiles[hero ? identity : GetComponent<RealmPlayer>().CharacterIndex];
            float cooldown = settings.ultimate.cooldown *
                (QuestCampaign.Current.Progress(hero ? identity : GetComponent<RealmPlayer>().CharacterIndex).Has(OooRelic.TurboBattery) ? .75f : 1f);
            return Mathf.Clamp01(1f - ultimateRemaining / Mathf.Max(.01f, cooldown));
        }
        internal float CooldownDuration(CombatCommand command)
        {
            var p = profiles[GetComponent<RealmPlayer>().CharacterIndex];
            var strike = command switch
            {
                CombatCommand.Basic => p.basic,
                CombatCommand.Special => p.special,
                CombatCommand.Ability => p.ability,
                _ => p.ultimate
            };
            return Mathf.Max(.01f, strike.cooldown * (GetComponent<RealmPlayer>().Progress.Has(OooRelic.TurboBattery) ? .75f : 1f));
        }
        internal int ComboHits { get; private set; }
        internal int ComboDamage { get; private set; }
        internal float LastImpact { get; private set; }
        private CombatVisual strikeVisual;

        internal void RegisterImpact(int damage)
        {
            if (Time.time - LastImpact >= 3)
            {
                ComboHits = 0;
                ComboDamage = 0;
            }
            ComboHits++;
            ComboDamage += damage;
            LastImpact = Time.time;
        }

        private CombatProfile profile;
        private CombatProfile.Strike active;
        private bool striking, impacted, chainFirst, buffered;
        private float elapsed, stun;
        public CombatHealth Health { get; private set; }
        public bool Locked => Health.Depleted || stun > 0f || striking;
        public string Action => IsDowned ? "Abatido" : striking ? active.label :
            Health.Depleted ? "Fuera de combate" : stun > 0f ? (gesture.Length > 0 ? gesture : "Impacto") : "";
        public float Remaining(CombatCommand command) => Mathf.Max(0f, readyAt[(int)command] - Time.time);

        public void Equip(int index)
        {
            motor = GetComponent<PlayerMotor>();
            Health = GetComponent<CombatHealth>();
            hero = GetComponent<RealmPlayer>();
            identity = index;
            profile = profiles[index];
            Health.SetMaximum(hero.Progress.MaximumHealth, true);
            Health.Restore();
            System.Array.Clear(readyAt, 0, readyAt.Length);
            striking = buffered = false;
            stun = downedUntil = downedLoopAt = shieldUntil = 0f;
            gesture = "";
            replicaDowned = false;
            ComboHits = ComboDamage = 0;
            motor.ReleaseCombatPose();
        }

        public void Tick(float dt)
        {
            if (Health.Depleted)
            {
                if (downedUntil <= 0f) return;
                if (Time.time >= downedUntil) downedUntil = 0f;
                else if (downedLoopAt > 0f && Time.time >= downedLoopAt)
                {
                    downedLoopAt = 0f;
                    if (motor.SupportsPose(DownIdle)) motor.PlayCombatPose(DownIdle);
                }
                return;
            }
            if (stun > 0f)
            {
                stun -= dt;
                if (stun <= 0f) motor.ReleaseCombatPose();
                return;
            }
            if (!striking) return;
            elapsed += dt;
            if (!impacted && elapsed >= active.impactAt)
            {
                impacted = true;
                ResolveStrike();
            }
            if (buffered && elapsed >= active.duration * .8f)
            {
                Begin(profile.combo, CombatVisual.Combo, false);
                return;
            }
            if (elapsed >= active.duration)
            {
                striking = buffered = false;
                motor.ReleaseCombatPose();
            }
        }

        public bool TryCommand(CombatCommand command)
        {
            if (!RealmSession.HasAuthority || Health.Depleted || stun > 0f || motor.IsDodging || !motor.OnGround) return false;
            if (striking)
            {
                if (command != CombatCommand.Basic || !chainFirst || buffered || elapsed < active.impactAt * .7f)
                    return false;
                buffered = true;
                return true;
            }
            if (Remaining(command) > 0f) return false;

            var strike = command switch
            {
                CombatCommand.Special => profile.special,
                CombatCommand.Ability => profile.ability,
                CombatCommand.Ultimate => profile.ultimate,
                _ => profile.basic
            };
            readyAt[(int)command] = Time.time + strike.cooldown * (hero.Progress.Has(OooRelic.TurboBattery) ? .75f : 1f);
            Begin(strike, command switch
            {
                CombatCommand.Special => CombatVisual.Special,
                CombatCommand.Ability => CombatVisual.Ability,
                CombatCommand.Ultimate => CombatVisual.Ultimate,
                _ => CombatVisual.Basic
            }, command == CombatCommand.Basic);
            return true;
        }

        public bool ReceiveHit(int amount)
        {
            if (!RealmSession.HasAuthority || motor.IsDodging || amount <= 0) return false;
            if (Time.time < shieldUntil) amount = Mathf.Max(1, Mathf.CeilToInt(amount * .5f));
            if (hero.Progress.Has(OooRelic.CandyShield)) amount = Mathf.Max(1,amount * 4/5);
            if (!Health.Damage(amount)) return false;
            striking = buffered = false;
            stun = .36f;
            gesture = "";
            if (Health.Depleted && RealmSession.InRoom && ActivePlayers.Count > 1)
            {
                downedUntil = Time.time + 22f;
                downedLoopAt = Time.time + .65f;
                if (motor.SupportsPose(Fall)) motor.PlayCombatPose(Fall);
                else motor.PlayCombatPose(Down);
            }
            else motor.PlayCombatPose(Health.Depleted ? Down : Hit);
            RealmSession.CombatEffect(CombatVisual.Hit, transform.position + Vector3.up * .75f, transform.eulerAngles.y, new Color(1f,.5f,.32f));
            return true;
        }

        internal void ApplyDowned(bool value) => replicaDowned = value;

        internal bool TryReviveFrom(Vector3 helper)
        {
            if (!RealmSession.HasAuthority || !IsDowned || !Health.Depleted || Time.time >= downedUntil ||
                (transform.position - helper).sqrMagnitude > 2.8f * 2.8f ||
                Physics.Linecast(helper + Vector3.up * .7f, transform.position + Vector3.up * .5f, walls,
                    QueryTriggerInteraction.Ignore)) return false;
            downedUntil = downedLoopAt = 0f;
            Health.ApplyReplica(Mathf.CeilToInt(Health.Maximum * (QuestCampaign.Current.Progress(identity).Has(OooRelic.MintGrimoire) ? .6f : .4f)));
            PlayGesture(Revive, "Reanimado", .9f);
            return true;
        }

        internal bool TryHelpAlly()
        {
            foreach (var ally in ActivePlayers)
                if (ally != this && ally.TryReviveFrom(transform.position)) return true;
            return false;
        }

        internal void Celebrate()
        {
            if (RealmSession.HasAuthority && !Locked && motor.OnGround) PlayGesture(Victory, "Victoria", 1.4f);
        }

        private void PlayGesture(int state, string label, float duration)
        {
            gesture = label;
            stun = duration;
            if (motor.SupportsPose(state)) motor.PlayCombatPose(state);
        }

        private void Begin(CombatProfile.Strike strike, CombatVisual visual, bool canChain)
        {
            active = strike;
            strikeVisual = visual;
            elapsed = 0f;
            striking = true;
            impacted = buffered = false;
            chainFirst = canChain;
            motor.PlayCombatPose(Animator.StringToHash("Base Layer." + strike.state));
        }

        private void ResolveStrike()
        {
            var origin = transform.position + Vector3.up * .8f;
            var tint = StylizedCombatVFX.HeroTint(identity, strikeVisual);
            RealmSession.CombatEffect(strikeVisual, origin + Vector3.up * .12f, transform.eulerAngles.y, tint, identity);
            if (active.label == "Escudo de hielo")
            {
                shieldUntil = Time.time + 2.5f;
                effects.Burst(origin, profile.tint, 15);
                return;
            }
            var forward = transform.forward;
            hitTargets.Clear();
            float dotLimit = Mathf.Cos(active.halfAngle * Mathf.Deg2Rad);
            int count = Physics.OverlapSphereNonAlloc(origin, active.range, strikeHits, targetMask, QueryTriggerInteraction.Collide);
            while (count == strikeHits.Length)
            {
                System.Array.Resize(ref strikeHits, strikeHits.Length * 2);
                count = Physics.OverlapSphereNonAlloc(origin, active.range, strikeHits, targetMask, QueryTriggerInteraction.Collide);
            }
            for (int i = 0; i < count; i++)
            {
                var hurtbox = strikeHits[i];
                strikeHits[i] = null;
                var enemy = hurtbox.GetComponentInParent<CombatTarget>();
                if (!enemy || !hitTargets.Add(enemy)) continue;
                var aim = enemy.AimPoint;
                var offset = aim - origin;
                var planar = Vector3.ProjectOnPlane(offset, Vector3.up);
                if (offset.sqrMagnitude > active.range * active.range ||
                    (planar.sqrMagnitude > .001f && Vector3.Dot(forward, planar.normalized) < dotLimit) ||
                    Physics.Linecast(origin, aim, walls, QueryTriggerInteraction.Ignore))
                    continue;
                if (enemy.State != CorruptionState.Corrupted) continue;
                var load = hero.Progress;
                int damage = active.damage + load.Level - 1 + (load.Has(OooRelic.GrassSword) ? 4 : 0);
                int dealt = enemy.TakeStrike(damage, tint, true);
                if (dealt <= 0) continue;
                bool strong = strikeVisual != CombatVisual.Basic;
                RealmSession.CombatEffect(strong ? CombatVisual.HeavyHit : CombatVisual.Hit, aim,
                    transform.eulerAngles.y, tint, identity, dealt, strong);
                if (load.Has(OooRelic.FireFang)) Health.Recover(3);
                if (load.Has(OooRelic.FrostCrown)) enemy.Slow();
                if (load.Has(OooRelic.LavaCore)) enemy.Burn(profile.tint);
                if (load.Has(OooRelic.BassAxe) && active.halfAngle > 90) enemy.TakeStrike(4,profile.tint);
            }
        }
    }
}
