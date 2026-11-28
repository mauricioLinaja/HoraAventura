using UnityEngine;

namespace HoraAventura
{
    public abstract class WorldInteractable : MonoBehaviour
    {
        public abstract string InteractionLabel { get; }
        public abstract void Interact(GameObject actor);
    }
}
