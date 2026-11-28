using UnityEngine;

namespace SnowballRush.Rendering
{
    public static class Palette
    {
        public static readonly Color Ground = new Color(0.80f, 0.90f, 1.00f);
        public static readonly Color Track = new Color(0.62f, 0.76f, 0.97f);
        public static readonly Color RailA = new Color(1.00f, 0.36f, 0.45f);
        public static readonly Color RailB = Color.white;
        public static readonly Color Snow = Color.white;
        public static readonly Color SnowSpeck = new Color(0.62f, 0.80f, 1.00f);
        public static readonly Color Rock = new Color(0.33f, 0.30f, 0.45f);
        public static readonly Color Gem = new Color(0.20f, 0.90f, 0.95f);
        public static readonly Color Finish = new Color(1.00f, 0.80f, 0.20f);
        public static readonly Color Cta = new Color(0.20f, 0.80f, 0.35f);
        public static readonly Color Danger = new Color(1.00f, 0.25f, 0.30f);
        public static readonly Color Dark = new Color(0.12f, 0.14f, 0.25f);
        public static readonly Color Trunk = new Color(0.45f, 0.30f, 0.20f);

        public static Color Leaves(int tier) => new Color(0.2f, 0.55f + tier * 0.06f, 0.4f);

        // Cool to hot as the multiplier climbs.
        public static Color WallTier(int index, int count)
        {
            float t = count <= 1 ? 0f : index / (float)(count - 1);
            return Color.HSVToRGB(Mathf.Lerp(0.55f, 0.95f, t), 0.65f, 1f);
        }
    }
}
