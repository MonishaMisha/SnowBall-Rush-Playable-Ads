using System.Collections.Generic;
using UnityEngine;

namespace SnowballRush.Rendering
{
    /// <summary>
    /// Low-poly unit meshes matching Unity's primitive dimensions (no colliders, unlike
    /// GameObject.CreatePrimitive, so PhysX stays out of the build). The editor's prefab tools
    /// save these as the assets in Art/Meshes that every prefab uses.
    /// </summary>
    public static class MeshFactory
    {
        const int SphereSegments = 20;
        const int SphereRings = 14;
        const int CylinderSegments = 14;

        /// <summary>A new, readable mesh, ready to be saved as an asset.</summary>
        public static Mesh Build(PrimitiveType type)
        {
            switch (type)
            {
                case PrimitiveType.Sphere: return BuildSphere(SphereSegments, SphereRings);
                case PrimitiveType.Cylinder: return BuildCylinder(CylinderSegments);
                case PrimitiveType.Cube: return BuildCube();
                default: throw new System.NotSupportedException(type.ToString());
            }
        }

        // Unity treats clockwise winding (seen from outside) as the front face.

        static Mesh BuildCube()
        {
            var v = new List<Vector3>(24);
            var n = new List<Vector3>(24);
            var t = new List<int>(36);
            Vector3[] normals = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };

            foreach (var normal in normals)
            {
                var up = normal.y != 0f ? Vector3.forward : Vector3.up;
                var right = Vector3.Cross(up, normal);
                int b = v.Count;
                v.Add((normal - right - up) * 0.5f);
                v.Add((normal - right + up) * 0.5f);
                v.Add((normal + right + up) * 0.5f);
                v.Add((normal + right - up) * 0.5f);
                n.Add(normal); n.Add(normal); n.Add(normal); n.Add(normal);
                t.Add(b); t.Add(b + 2); t.Add(b + 1);
                t.Add(b); t.Add(b + 3); t.Add(b + 2);
            }
            return Finish("Cube", v, n, t);
        }

        static Mesh BuildSphere(int segments, int rings)
        {
            var v = new List<Vector3>();
            var n = new List<Vector3>();
            var t = new List<int>();

            for (int ring = 0; ring <= rings; ring++)
            {
                float polar = Mathf.PI * ring / rings;
                for (int seg = 0; seg <= segments; seg++)
                {
                    float azimuth = 2f * Mathf.PI * seg / segments;
                    var dir = new Vector3(Mathf.Sin(polar) * Mathf.Cos(azimuth), Mathf.Cos(polar), Mathf.Sin(polar) * Mathf.Sin(azimuth));
                    v.Add(dir * 0.5f);
                    n.Add(dir);
                }
            }

            int stride = segments + 1;
            for (int ring = 0; ring < rings; ring++)
            for (int seg = 0; seg < segments; seg++)
            {
                int a = ring * stride + seg;
                int b = a + stride;
                t.Add(a); t.Add(a + 1); t.Add(b);
                t.Add(a + 1); t.Add(b + 1); t.Add(b);
            }
            return Finish("Sphere", v, n, t);
        }

        static Mesh BuildCylinder(int segments)
        {
            // Unity's cylinder: 1 unit wide, 2 units tall.
            var v = new List<Vector3>();
            var n = new List<Vector3>();
            var t = new List<int>();

            for (int i = 0; i <= segments; i++)
            {
                float a = 2f * Mathf.PI * i / segments;
                var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                v.Add(dir * 0.5f + Vector3.down);
                v.Add(dir * 0.5f + Vector3.up);
                n.Add(dir);
                n.Add(dir);
                if (i == segments) continue;
                int b = i * 2;
                t.Add(b); t.Add(b + 1); t.Add(b + 2);
                t.Add(b + 1); t.Add(b + 3); t.Add(b + 2);
            }

            AddCap(v, n, t, segments, 1f);
            AddCap(v, n, t, segments, -1f);
            return Finish("Cylinder", v, n, t);
        }

        static void AddCap(List<Vector3> v, List<Vector3> n, List<int> t, int segments, float y)
        {
            var normal = new Vector3(0f, y, 0f);
            int centre = v.Count;
            v.Add(normal);
            n.Add(normal);
            for (int i = 0; i <= segments; i++)
            {
                float a = 2f * Mathf.PI * i / segments;
                v.Add(new Vector3(Mathf.Cos(a) * 0.5f, y, Mathf.Sin(a) * 0.5f));
                n.Add(normal);
                if (i == segments) continue;
                int k = centre + 1 + i;
                if (y > 0f) { t.Add(centre); t.Add(k + 1); t.Add(k); }
                else { t.Add(centre); t.Add(k); t.Add(k + 1); }
            }
        }

        static Mesh Finish(string name, List<Vector3> vertices, List<Vector3> normals, List<int> triangles)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
