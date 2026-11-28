using System.Collections.Generic;
using SnowballRush.Rendering;
using UnityEngine;

namespace SnowballRush.Effects
{
    /// <summary>
    /// Bursts of instances of one particle prefab, recycled once they fade out. A ParticleSystem
    /// would look nicer but costs a whole engine module, and these bursts are on screen for half a second.
    /// </summary>
    public sealed class ParticlePool
    {
        readonly Transform _root;
        readonly Debris _prefab;
        readonly List<Debris> _items = new List<Debris>(64);
        readonly List<Renderer> _renderers = new List<Renderer>(64);

        public ParticlePool(Transform root, Debris prefab)
        {
            _root = root;
            _prefab = prefab;
        }

        /// <param name="size">Scale multiplier on the prefab's own scale.</param>
        public void Burst(Vector3 position, Color color, int count, float speed = 6f, float size = 0.18f)
        {
            // The colour changes per burst, so it's applied here rather than in the prefab.
            var material = MaterialLibrary.Get(color);
            for (int i = 0; i < count; i++)
            {
                int index = Rent();
                var particle = _items[index];
                particle.transform.position = position;
                particle.transform.localScale = _prefab.transform.localScale * size * Random.Range(0.6f, 1.4f);
                _renderers[index].sharedMaterial = material;

                var dir = Random.insideUnitSphere;
                dir.y = Mathf.Abs(dir.y) + 0.4f; // always kick upwards a bit
                particle.Launch(dir.normalized * speed * Random.Range(0.5f, 1.2f), Random.insideUnitSphere * 720f, Random.Range(0.4f, 0.75f));
            }
        }

        int Rent()
        {
            for (int i = 0; i < _items.Count; i++)
                if (!_items[i].gameObject.activeSelf)
                    return i;

            var particle = Object.Instantiate(_prefab, _root);
            particle.name = _prefab.name;
            _items.Add(particle);
            _renderers.Add(particle.GetComponentInChildren<Renderer>());
            return _items.Count - 1;
        }
    }
}
