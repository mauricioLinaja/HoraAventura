using System;
using UnityEngine;

namespace HoraAventura
{
    [Serializable]
    internal sealed class RpgSave
    {
        public int experience, essence, cleared, puzzles, trials, beacons;
        public int fragments, chests;
        public int[] loads = new int[5];
        public int[] charges = { 3, 3, 3, 3, 3 };
        public float[] energy = { 3, 3, 3, 3, 3 };
    }

    public enum OooRelic
    {
        GrassSword, CandyShield, RoyalSeal, FrostCrown, PenguinBoots, ElasticGlove,
        LavaCore, FireFang, TurboBattery, BassAxe, MintGrimoire, HeartOfOoo
    }

    public readonly struct HeroProgress
    {
        public const int LevelCap = 20;
        public const int MaxCharges = 3;
        public readonly int Experience, Essence, Charges, Relics;
        public readonly float Energy;
        internal HeroProgress(RpgSave save, int hero)
        {
            Experience = save.experience;
            Essence = save.essence;
            Charges = save.charges[hero];
            Relics = save.loads[hero];
            Energy = save.energy[hero];
        }
        public int Level => 1 + Experience / 100;
        public int CurrentLevelExperience => Level == LevelCap ? 100 : Experience % 100;
        public int ExperienceForNextLevel => 100;
        public int Slots => Level >= 10 ? 3 : 2;
        public int MaximumHealth => 100 + (Level - 1) * 5 + (Has(OooRelic.HeartOfOoo) ? 20 : 0);
        public bool Has(OooRelic relic) => (Relics & (1 << (int)relic)) != 0;
    }

    public sealed partial class QuestCampaign
    {
        public HeroProgress Progress(int hero) => new HeroProgress(state.rpg, Mathf.Clamp(hero, 0, 4));
        public bool HasRelic(OooRelic relic) => (int)relic >= 0 && (int)relic < 12 && (state.rpg.cleared & (1 << (int)relic)) != 0;
        public bool RiftCleared(int id) => (state.rpg.cleared & (1 << id)) != 0;
        public bool PuzzleCleared(int id) => (state.rpg.puzzles & (1 << id)) != 0;
        public bool FragmentFound(int id) => (state.rpg.fragments & (1 << id)) != 0;
        public bool ChestOpened(int id) => (state.rpg.chests & (1 << id)) != 0;
        public int TrialMedal(int realm) => (state.rpg.trials >> (realm * 2)) & 3;
        public bool BeaconKnown(int region) => (state.rpg.beacons & (1 << region)) != 0;
        public float Exploration(int region)
        {
            if ((uint)region >= 4) return 0;
            return Count((state.rpg.fragments >> region * 5) & 31)
                / 9f + Count((state.rpg.chests >> region * 4) & 15) / 9f;
        }

        private static int Count(int bits)
        {
            int total = 0;
            while (bits != 0) { bits &= bits - 1; total++; }
            return total;
        }

        internal bool ClearRift(int id, bool challenge)
        {
            if ((uint)id >= 12 || !RealmSession.HasAuthority || challenge != RiftCleared(id)) return false;
            var next = state.Clone();
            next.rpg.cleared |= 1 << id;
            Reward(next.rpg, challenge ? 70 : 125, challenge ? 6 : 12);
            return Commit(next);
        }

        internal bool CompleteActivity(WorldActivity.Kind kind, int id, int medal = 0)
        {
            if (!RealmSession.HasAuthority || id < 0) return false;
            var next = state.Clone();
            var progress = next.rpg;
            switch (kind)
            {
                case WorldActivity.Kind.Puzzle when id < 4 && !PuzzleCleared(id):
                    progress.puzzles |= 1 << id;
                    Reward(progress, 75, 5);
                    break;
                case WorldActivity.Kind.Fragment when id < 20 && !FragmentFound(id):
                    progress.fragments |= 1 << id;
                    Reward(progress, 15, 1);
                    break;
                case WorldActivity.Kind.Chest when id < 16 && !ChestOpened(id):
                    progress.chests |= 1 << id;
                    Reward(progress, 35, 4);
                    break;
                case WorldActivity.Kind.Beacon when id < 4 && !BeaconKnown(id):
                    progress.beacons |= 1 << id;
                    break;
                case WorldActivity.Kind.Trial when id < 4 && medal >= 1 && medal <= 3 && medal > TrialMedal(id):
                    progress.trials = (progress.trials & ~(3 << (id * 2))) | (medal << (id * 2));
                    Reward(progress, 35 * medal, medal);
                    break;
                default: return false;
            }
            return Commit(next);
        }

        internal bool ToggleRelic(int hero, OooRelic relic)
        {
            if (!RealmSession.HasAuthority || (uint)hero >= 5 || !HasRelic(relic)) return false;
            int bit = 1 << (int)relic;
            int equipped = state.rpg.loads[hero];
            if ((equipped & bit) == 0 && Count(equipped) >= Progress(hero).Slots) return false;
            var next = state.Clone();
            next.rpg.loads[hero] ^= bit;
            return Commit(next);
        }

        internal bool SetSupplies(int hero, int charges, float energy)
        {
            if (!RealmSession.HasAuthority || (uint)hero >= 5 || !float.IsFinite(energy)) return false;
            var next = state.Clone();
            next.rpg.charges[hero] = Mathf.Clamp(charges, 0, HeroProgress.MaxCharges);
            next.rpg.energy[hero] = Mathf.Clamp(energy, 0, 3);
            return Commit(next, hero);
        }

        private static void Reward(RpgSave save, int xp, int essence)
        {
            save.experience = Mathf.Min(1900, save.experience + xp);
            save.essence = (int)Math.Min(int.MaxValue, (long)save.essence + essence);
        }

        internal static bool ValidateRpg(RpgSave save) =>
            save != null && save.experience >= 0 && save.experience <= 1900 && save.essence >= 0 &&
            (save.cleared & ~4095) == 0 && (save.puzzles & ~15) == 0 && (save.beacons & ~15) == 0 &&
            (save.trials & ~255) == 0 && (save.fragments & ~1048575) == 0 && (save.chests & ~65535) == 0 &&
            save.loads?.Length == 5 && save.charges?.Length == 5 && save.energy?.Length == 5 &&
            Array.TrueForAll(save.loads, i => (i & ~save.cleared) == 0 && Count(i) <= (save.experience >= 900 ? 3 : 2)) &&
            Array.TrueForAll(save.charges, n => n >= 0 && n <= 3) &&
            Array.TrueForAll(save.energy, n => float.IsFinite(n) && n >= 0 && n <= 3);
    }
}
