using UnityEngine;
namespace HoraAventura
{
    public sealed class MinimapRealmConfig : ScriptableObject
    {
        public string realm;
        public Rect world;
        public Texture2D map;
        public int emblem;
    }
    public static class MinimapWorldMapper
    {
        public static Vector2 ToUV(MinimapRealmConfig config, Vector3 position) =>
            new Vector2((position.x - config.world.x) / config.world.width,
                (position.z - config.world.y) / config.world.height);
    }
}
