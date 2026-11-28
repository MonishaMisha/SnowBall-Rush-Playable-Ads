using System;
using System.Collections.Generic;
using UnityEngine;

namespace SnowballRush.Rendering
{
    /// <summary>
    /// One material per colour, cloned from the base material in GameSettings.
    /// The base material lives in the scene's dependency graph, which is what keeps its
    /// shader in a stripped WebGL build (Shader.Find on an unreferenced shader returns null).
    /// </summary>
    public static class MaterialLibrary
    {
        static readonly Dictionary<Color, Material> s_cache = new Dictionary<Color, Material>();
        static Material s_base;

        public static void Initialize(Material baseMaterial)
        {
            s_base = baseMaterial;
            s_cache.Clear(); // statics survive play mode when domain reload is disabled
        }

        public static Material Get(Color color)
        {
            if (s_cache.TryGetValue(color, out var material) && material != null)
                return material;

            if (s_base == null)
                throw new InvalidOperationException("MaterialLibrary used before Initialize(). Is GameSettings.BaseMaterial assigned?");

            material = new Material(s_base)
            {
                name = $"{s_base.name} #{ColorUtility.ToHtmlStringRGB(color)}",
                color = color,
            };
            s_cache[color] = material;
            return material;
        }
    }
}
