using SnowballRush.Effects;
using SnowballRush.Rendering;
using UnityEngine;

namespace SnowballRush.Gameplay
{
    public sealed class SmashWall : MonoBehaviour
    {
        [Tooltip("Blocks that fly apart when the wall breaks. Tinted with the wall's tier colour at runtime.")]
        [SerializeField] Renderer[] _blocks;
        [Tooltip("Tinted a lighter shade of the tier colour at runtime.")]
        [SerializeField] Renderer _floorBand;
        [SerializeField] TextMesh _label;

        public int Index { get; private set; }
        public int Multiplier => Index + 2; // the run itself is x1
        public Color Color { get; private set; }
        public float Z => transform.position.z;
        public bool IsBroken { get; private set; }

        public void Setup(int index, int count)
        {
            Index = index;
            Color = Palette.WallTier(index, count);
            gameObject.name = $"SmashWall x{Multiplier}";

            // The tier colour depends on how many walls there are, so it's applied here
            // rather than authored in the prefab (whose material is only a preview).
            var blockMaterial = MaterialLibrary.Get(Color);
            foreach (var block in _blocks)
                block.sharedMaterial = blockMaterial;
            if (_floorBand != null)
                _floorBand.sharedMaterial = MaterialLibrary.Get(Color.Lerp(Color, Color.white, 0.5f));
            if (_label != null)
                _label.text = "x" + Multiplier;
        }

        public void Break(Vector3 hitPoint)
        {
            if (IsBroken) return;
            IsBroken = true;

            foreach (var block in _blocks)
            {
                var away = block.transform.position - hitPoint;
                away.y = Mathf.Abs(away.y) + 1.5f;
                var velocity = away.normalized * Random.Range(6f, 11f) + Vector3.forward * 6f;
                block.gameObject.AddComponent<Debris>().Launch(velocity, Random.insideUnitSphere * 400f, 1.6f);
            }
        }
    }
}
