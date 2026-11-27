using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HoraAventura
{
    public sealed class CharacterShowcase : MonoBehaviour
    {
        [Serializable]
        public sealed class FormChange
        {
            public int target;
            public AnimationClip departure;
            public AnimationClip arrival;
        }

        [Serializable]
        public sealed class Entry
        {
            public string id;
            public string label;
            public string group;
            public GameObject model;
            public AnimationClip idle;
            public AnimationClip action;
            public FormChange[] forms;
        }

        public Entry[] entries;
        public Camera stageCamera;
        public GameObject editPreview;
        public ParticleSystem transitionParticles;

        private int selection;
        private GameObject instance;
        private Animator animator;
        private float orbitAngle;
        private float eyeHeight;
        private float distance;
        private Vector2 selectionScroll;
        private Coroutine activeTransition;
        private GUIStyle heading;
        private GUIStyle detail;
        private GUIStyle section;
        private GUIStyle entryStyle;

        public int SelectedIndex => selection;
        public string SelectedId => entries[selection].id;
        public bool ChangingForm => activeTransition != null;
        public Animator ActiveAnimator => animator;

        private void Start()
        {
            if (editPreview) editPreview.SetActive(false);
            if (entries.Length > 0) Show(0);
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || entries.Length == 0) return;
            if (keyboard.leftArrowKey.wasPressedThisFrame) Show((selection + entries.Length - 1) % entries.Length);
            if (keyboard.rightArrowKey.wasPressedThisFrame) Show((selection + 1) % entries.Length);
            if (keyboard.spaceKey.wasPressedThisFrame) PlayAction();
            float turn = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
            if (turn != 0f)
            {
                orbitAngle += turn * Time.unscaledDeltaTime * 80f;
                UpdateCamera();
            }
        }

        public void Show(int index)
        {
            if (index < 0 || index >= entries.Length) return;
            if (activeTransition != null)
            {
                StopCoroutine(activeTransition);
                activeTransition = null;
            }
            Select(index, null);
        }

        public void PlayAction()
        {
            if (activeTransition == null) Play(entries[selection].action);
        }

        public void PlayIdle()
        {
            if (activeTransition == null) Play(entries[selection].idle);
        }

        public void ChangeForm(int formIndex)
        {
            var current = entries[selection];
            if (activeTransition != null || current.forms == null || formIndex < 0 || formIndex >= current.forms.Length)
                return;
            activeTransition = StartCoroutine(SwapForm(current.forms[formIndex]));
        }

        private IEnumerator SwapForm(FormChange change)
        {
            Play(change.departure);
            yield return new WaitForSeconds(Mathf.Max(0.15f, change.departure ? change.departure.length : 0.2f));
            if (transitionParticles != null)
            {
                transitionParticles.transform.position = Vector3.up * eyeHeight;
                transitionParticles.Play();
            }
            Select(change.target, change.arrival);
            if (change.arrival != null) yield return new WaitForSeconds(change.arrival.length);
            yield return new WaitForSeconds(0.2f);
            PlayIdleAfterTransition();
        }

        private void PlayIdleAfterTransition()
        {
            activeTransition = null;
            PlayIdle();
        }

        private void Select(int index, AnimationClip arrival)
        {
            selection = index;
            if (instance)
            {
                instance.SetActive(false);
                Destroy(instance);
            }
            var entry = entries[index];
            instance = Instantiate(entry.model, transform);
            instance.name = entry.label;
            animator = instance.GetComponentInChildren<Animator>();
            Play(arrival != null ? arrival : entry.idle);
            // Soft-fit to the currently visible model, including flying forms above the stage.
            var renderers = instance.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;
            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
            eyeHeight = Mathf.Max(0.38f, bounds.center.y);
            distance = Mathf.Max(1.8f, Mathf.Max(bounds.size.y, bounds.size.x) * 2.5f);
            orbitAngle = 0f;
            UpdateCamera();
        }

        private void UpdateCamera()
        {
            if (!stageCamera) return;
            var target = Vector3.up * eyeHeight;
            var direction = Quaternion.Euler(0f, orbitAngle, 0f) * new Vector3(-0.25f, 0.12f, 1f);
            var cameraRight = Vector3.Cross(Vector3.up, -direction).normalized;
            var look = target - cameraRight * (distance * 0.13f);
            stageCamera.transform.SetPositionAndRotation(look + direction * distance, Quaternion.LookRotation(-direction));
        }

        private void Play(AnimationClip clip)
        {
            if (clip && animator && animator.isActiveAndEnabled)
                animator.Play(Animator.StringToHash(clip.name), 0, 0f);
        }

        private void OnGUI()
        {
            if (entries == null || entries.Length == 0) return;
            if (heading == null)
            {
                heading = new GUIStyle(GUI.skin.label) { fontSize = 23, fontStyle = FontStyle.Bold };
                detail = new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true };
                section = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold };
                entryStyle = new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleLeft, padding = new RectOffset(9, 4, 2, 2) };
            }
            var previous = GUI.matrix;
            var scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            GUILayout.BeginArea(new Rect(24, 24, 280, 650), GUI.skin.box);
            GUILayout.Label("Character Showcase", heading);
            GUILayout.Label("← → personaje   ·   A / D girar", detail);
            selectionScroll = GUILayout.BeginScrollView(selectionScroll, GUILayout.Height(565));
            string precedingGroup = null;
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].group != precedingGroup)
                {
                    precedingGroup = entries[i].group;
                    GUILayout.Space(8);
                    GUILayout.Label(precedingGroup, section);
                }
                var previousColor = GUI.backgroundColor;
                if (i == selection) GUI.backgroundColor = new Color(0.38f, 0.83f, 0.78f);
                if (GUILayout.Button(entries[i].label, entryStyle, GUILayout.Height(26))) Show(i);
                GUI.backgroundColor = previousColor;
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();

            var current = entries[selection];
            GUILayout.BeginArea(new Rect(340, 570, 880, 128), GUI.skin.box);
            GUILayout.Label(current.label, heading);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Reposo", GUILayout.Width(93))) PlayIdle();
            if (GUILayout.Button("Acción de muestra", GUILayout.Width(142))) PlayAction();
            if (current.forms != null)
            {
                for (int i = 0; i < current.forms.Length; i++)
                    if (GUILayout.Button("Cambiar a " + entries[current.forms[i].target].label)) ChangeForm(i);
            }
            GUILayout.EndHorizontal();
            GUILayout.Label(activeTransition != null ? "Cambio de forma…" : (current.action ? current.action.name : ""), detail);
            GUILayout.EndArea();
            GUI.matrix = previous;
        }
    }
}
