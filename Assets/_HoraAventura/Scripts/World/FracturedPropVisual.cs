using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace HoraAventura
{
    public sealed class FracturedPropVisual : MonoBehaviour
    {
        [SerializeField] private Transform movingPart;
        [SerializeField] private float bob, spin;
        [SerializeField] private bool large, portalSwirl;
        [SerializeField] private Transform lid;
        private static readonly List<FracturedPropVisual> Active = new();
        private Renderer[] renderers;
        private ShadowCastingMode[] authoredShadows;
        private Vector3 restPosition;
        private Quaternion restRotation, closedLid;
        private float angle, targetAngle;
        private bool configured;
        private bool visible = true, shadows = true;

        private void Awake()
        {
            renderers = GetComponentsInChildren<Renderer>(true);
            authoredShadows = new ShadowCastingMode[renderers.Length];
            for (int i = 0; i < renderers.Length; i++) authoredShadows[i] = renderers[i].shadowCastingMode;
            if (movingPart)
            {
                restPosition = movingPart.localPosition;
                restRotation = movingPart.localRotation;
            }
            if (lid) closedLid = lid.localRotation;
        }
        private void OnEnable() => Active.Add(this);
        private void OnDisable() => Active.Remove(this);

        internal void SetOpened(bool open)
        {
            if (!lid) return;
            targetAngle = open ? 102 : 0;
            if (configured) return;
            configured = true;
            angle = targetAngle;
            PoseLid();
        }

        private void PoseLid() => lid.localRotation = closedLid * Quaternion.AngleAxis(angle, Vector3.right);

        internal static void Tick(Vector3 eye, bool refreshDistances)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            foreach (var prop in Active)
            {
                if (refreshDistances) prop.SetDistance((prop.transform.position - eye).sqrMagnitude);
                prop.Animate();
            }
        }

        private void SetDistance(float sqr)
        {
            if (large) return;
            bool draw = sqr < 90f * 90f;
            bool cast = sqr < 24f * 24f;
            if (draw != visible)
            {
                visible = draw;
                foreach (var renderer in renderers) renderer.forceRenderingOff = !draw;
            }
            if (shadows == cast) return;
            shadows = cast;
            for (int i = 0; i < renderers.Length; i++)
                renderers[i].shadowCastingMode = cast ? authoredShadows[i] : ShadowCastingMode.Off;
        }

        private void Animate()
        {
            if (lid && !Mathf.Approximately(angle, targetAngle))
            {
                angle = Mathf.MoveTowards(angle, targetAngle, 118f * Time.deltaTime);
                PoseLid();
            }
            if (!visible || (!shadows && !large) || !movingPart) return;
            float time = Time.time;
            movingPart.localPosition = restPosition + Vector3.up * (bob * Mathf.Sin(time * 1.6f));
            float rotation = portalSwirl ? Mathf.Sin(time * .75f) * spin : time * spin;
            Vector3 axis = portalSwirl ? Vector3.forward : Vector3.up;
            movingPart.localRotation = Quaternion.AngleAxis(rotation, axis) * restRotation;
        }
    }
}
