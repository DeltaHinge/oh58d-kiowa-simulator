using UnityEngine;

/// <summary>
/// Simple procedural terrain using fBm noise.
/// Attach to an empty GameObject; it generates a mesh at Start.
/// </summary>
public class ProceduralTerrain : MonoBehaviour
{
    public int segments = 64;
    public float size = 1200f;
    public float heightScale = 28f;
    public float falloffRadius = 700f;

    void Start()
    {
        Generate();
    }

    void Generate()
    {
        Mesh mesh = new Mesh();
        Vector3[] vertices = new Vector3[(segments + 1) * (segments + 1)];
        int[] triangles = new int[segments * segments * 6];
        Color[] colors = new Color[vertices.Length];

        for (int z = 0; z <= segments; z++)
        {
            for (int x = 0; x <= segments; x++)
            {
                float px = (x / (float)segments - 0.5f) * size;
                float pz = (z / (float)segments - 0.5f) * size;
                float dist = Mathf.Sqrt(px * px + pz * pz);
                float falloff = Mathf.Max(0f, 1f - dist / falloffRadius);
                float h = Fbm(px * 0.01f, pz * 0.01f, 3) * heightScale * falloff;
                h = Mathf.Max(0f, h);

                int i = z * (segments + 1) + x;
                vertices[i] = new Vector3(px, h, pz);

                Color c = h < 2f ? new Color(0.72f, 0.63f, 0.44f)
                        : h < 8f ? new Color(0.42f, 0.48f, 0.28f)
                        : h < 16f ? new Color(0.35f, 0.41f, 0.25f)
                        : new Color(0.29f, 0.33f, 0.22f);
                colors[i] = c;
            }
        }

        int t = 0;
        for (int z = 0; z < segments; z++)
        {
            for (int x = 0; x < segments; x++)
            {
                int i = z * (segments + 1) + x;
                triangles[t++] = i;
                triangles[t++] = i + segments + 1;
                triangles[t++] = i + 1;
                triangles[t++] = i + 1;
                triangles[t++] = i + segments + 1;
                triangles[t++] = i + segments + 2;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.colors = colors;
        mesh.RecalculateNormals();

        var mf = gameObject.AddComponent<MeshFilter>();
        var mr = gameObject.AddComponent<MeshRenderer>();
        mf.mesh = mesh;
        mr.material = new Material(Shader.Find("Standard")) { color = Color.white };
        mr.material.SetFloat("_Glossiness", 0f);
    }

    float Hash(float x, float z)
    {
        float n = Mathf.Sin(x * 127.1f + z * 311.7f) * 43758.5453f;
        return n - Mathf.Floor(n);
    }

    float Noise(float x, float z)
    {
        int xi = Mathf.FloorToInt(x), zi = Mathf.FloorToInt(z);
        float xf = x - xi, zf = z - zi;
        float u = xf * xf * (3f - 2f * xf);
        float v = zf * zf * (3f - 2f * zf);
        float a = Hash(xi, zi);
        float b = Hash(xi + 1, zi);
        float c = Hash(xi, zi + 1);
        float d = Hash(xi + 1, zi + 1);
        return a + (b - a) * u + (c - a) * v + (a - b - c + d) * u * v;
    }

    float Fbm(float x, float z, int octaves)
    {
        float value = 0f, amp = 0.5f, freq = 1f;
        for (int i = 0; i < octaves; i++)
        {
            value += Noise(x * freq, z * freq) * amp;
            amp *= 0.5f;
            freq *= 2f;
        }
        return value;
    }
}
