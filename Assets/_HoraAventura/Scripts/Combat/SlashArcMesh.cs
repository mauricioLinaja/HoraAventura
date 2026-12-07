using UnityEngine;

namespace HoraAventura
{
    internal static class SlashArcMesh
    {
        internal static Mesh Create(float degrees)
        {
            const int segments = 32;
            var positions = new Vector3[(segments+1)*2];
            var texCoord = new Vector2[positions.Length];
            var triangles = new int[segments*6];
            for (int i = 0; i <= segments; i++)
            {
                float u = (float)i / segments;
                float angle = (u-.5f)*degrees*Mathf.Deg2Rad;
                float width = .36f*Mathf.Pow(Mathf.Sin(u*Mathf.PI),.72f);
                var radial = new Vector3(Mathf.Sin(angle), .10f*Mathf.Sin(angle*1.3f), Mathf.Cos(angle));
                int index = i*2;
                positions[index] = radial*(1-width);
                positions[index+1] = radial;
                texCoord[index] = new Vector2(u,0);
                texCoord[index+1] = new Vector2(u,1);
                if (i == segments) continue;
                int j = i*6;
                triangles[j] = index;
                triangles[j+1] = index+2;
                triangles[j+2] = index+1;
                triangles[j+3] = index+1;
                triangles[j+4] = index+2;
                triangles[j+5] = index+3;
            }
            var mesh = new Mesh { name = "Tapered slash crescent", vertices = positions, uv = texCoord, triangles = triangles };
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
