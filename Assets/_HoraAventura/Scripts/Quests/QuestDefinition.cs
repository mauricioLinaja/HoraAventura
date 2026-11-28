using System;
using UnityEngine;

namespace HoraAventura
{
    public enum QuestEvent { Talk, Explore, Purify, Recruit }
    public enum QuestStatus { Locked, Available, Active, Ready, Rewarded }

    public sealed class QuestDefinition : ScriptableObject
    {
        [Serializable]
        public struct Objective
        {
            public QuestEvent eventType;
            public string targetId;
            public string description;
        }

        public string id;
        public string title;
        public bool secondary;
        public string giverId;
        public string prerequisiteId;
        [Min(1)] public int reward;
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

        public QuestDialogue(string[] lines, string questId = null, DialogueAction action = DialogueAction.Talk)
        {
            Lines = lines;
            QuestId = questId;
            Action = action;
        }
    }
}
