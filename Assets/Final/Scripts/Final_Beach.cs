using UnityEngine;

// 해변: 넓은 격자를 반복문으로 만들고, 해안선에서 떨어진 거리로 높이를 정함
// 해안선은 사인을 섞어 구불구불하게, 물 쪽은 완만하게 잠기고 땅 쪽은 모래언덕이 생김
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_Beach : MonoBehaviour
{
    public float shoreX = -6f;          // 해안선이 지나는 x 위치
    public float minX = -70f, maxX = -1f;
    public float minZ = -40f, maxZ = 70f;
    public float duneHeight = 1.2f;     // 모래언덕 높이
    [Range(10, 150)] public int resX = 70;
    [Range(10, 150)] public int resZ = 110;

    Mesh mesh;

    void OnEnable()
    {
        mesh = new Mesh();
        mesh.name = "Beach";
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        GetComponent<MeshFilter>().mesh = mesh;
        BuildMesh();
    }

    void OnValidate()
    {
        if (mesh != null) BuildMesh();
    }

    // 해안선 위치: z에 따라 앞뒤로 구불구불
    public float Shore(float z)
    {
        return shoreX + 1.2f * Mathf.Sin(z * 0.15f) + 0.6f * Mathf.Sin(z * 0.37f + 1f);
    }

    // (x, z) 위치의 모래 높이
    public float Height(float x, float z)
    {
        float d = Shore(z) - x;                           // 해안선에서 땅 쪽으로 간 거리 (물 쪽은 음수)
        if (d < 0) return Mathf.Max(0.05f * d, -0.6f);    // 물속: 완만하게 깊어짐
        float land = Mathf.Min(0.12f * d, duneHeight);    // 땅: 올라가다 언덕 높이에서 멈춤
        float bump = 0.25f * Mathf.Sin(x * 0.3f) * Mathf.Sin(z * 0.25f) * Mathf.Min(d / 10f, 1f);
        return land + bump;
    }

    void BuildMesh()
    {
        int cx = resX + 1, cz = resZ + 1;
        Vector3[] vertices = new Vector3[cx * cz];
        Vector2[] uv = new Vector2[vertices.Length];
        for (int j = 0; j < cz; j++)
        {
            float z = Mathf.Lerp(minZ, maxZ, (float)j / resZ);
            for (int i = 0; i < cx; i++)
            {
                float x = Mathf.Lerp(minX, maxX, (float)i / resX);
                vertices[j * cx + i] = new Vector3(x, Height(x, z), z);
                uv[j * cx + i] = new Vector2(x * 0.25f, z * 0.25f);   // 모래 무늬가 반복되게
            }
        }

        int[] triangles = new int[resX * resZ * 6];
        int t = 0;
        for (int j = 0; j < resZ; j++)
        {
            for (int i = 0; i < resX; i++)
            {
                int a = j * cx + i, b = a + 1, c = a + cx, d = c + 1;
                triangles[t++] = a; triangles[t++] = c; triangles[t++] = b;
                triangles[t++] = b; triangles[t++] = c; triangles[t++] = d;
            }
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}
