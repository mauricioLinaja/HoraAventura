using System;
using UnityEngine;

namespace HoraAventura
{
    public enum QuestEvent { Talk, Explore, Purify, Recruit, ClearRift, SolvePuzzle, TimeTrial, Fragment, Chest, DefendNpc, Escort, UnlockGate }
    public enum QuestStatus { Locked, Available, Active, Ready, Rewarded }

    public sealed class QuestDefinition : ScriptableObject
    {
        [Serializable]
        public struct Objective
        {
            public QuestEvent eventType;
            public string targetId;
            public string description;
            [Min(1)] public int required;
            public int Required => Mathf.Max(required, 1);
        }

        public string id;
        public string title;
        [TextArea] public string summary;
        public bool connectedWorld;
        public RegionalSeal grantsSeal;
        public string completionAnimation;
        public string completionNpc;
        public string Summary => string.IsNullOrWhiteSpace(summary) && offer?.Length > 0 ? offer[0] : summary;
        public bool secondary;
        public string giverId;
        public string prerequisiteId;
        [Min(0)] public int reward;
        public Objective[] objectives;
        [TextArea] public string[] offer;
        [TextArea] public string[] reminder;
        [TextArea] public string[] turnIn;
        [TextArea] public string[] completed;
    }

    public enum DialogueAction { Talk, Accept, Claim }

    public sealed class QuestDialogue
    {
        public readonly string[] Lines;
        public readonly string QuestId;
        public readonly DialogueAction Action;
        public readonly string CompletionAnimation;
        public readonly string CompletionNpc;

        public QuestDialogue(string[] lines, string questId = null, DialogueAction action = DialogueAction.Talk, string completionAnimation = null, string completionNpc = null)
        {
            Lines = lines;
            QuestId = questId;
            Action = action;
            CompletionAnimation = completionAnimation;
            CompletionNpc = completionNpc;
        }
    }
}
