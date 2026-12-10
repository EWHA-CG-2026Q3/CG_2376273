using UnityEngine;

// 화분에 심은 큰 잎 식물 (장식용)
// 베지어 곡선으로 휘어진 잎 하나를, 반복문으로 각도를 바꿔 가며 여러 장 만듦
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_Plant : MonoBehaviour
{
    [Range(1, 30)] public int leafCount = 13;
    public float reach = 0.75f;       // 잎이 옆으로 뻗는 거리
    public float height = 0.95f;      // 잎이 위로 솟는 높이
    public float leafWidth = 0.26f;   // 잎의 폭

    const int segments = 14;          // 잎 하나의 칸 수
    Mesh mesh;

    void OnEnable()
    {
        mesh = new Mesh();
        mesh.name = "Plant";
        GetComponent<MeshFilter>().mesh = mesh;
        BuildMesh();
    }

    void OnValidate()
    {
        if (mesh != null) BuildMesh();
    }

    void BuildMesh()
    {
        int perLeaf = (segments + 1) * 3;      // 한 칸에 점 3개: 왼쪽, 잎맥, 오른쪽
        Vector3[] vertices = new Vector3[leafCount * perLeaf];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[leafCount * segments * 12];
        int n = 0;

        for (int k = 0; k < leafCount; k++)
        {
            // 잎마다 방향과 크기를 다르게
            float angle = k * 137.5f * Mathf.PI / 180f;         // 실제 식물이 잎을 내는 각도
            float outer = (float)(k + 1) / leafCount;           // 1에 가까울수록 바깥으로 눕는 잎
            float r = reach * (0.35f + 0.65f * outer);
            float h = height * (1.25f - 0.5f * outer);

            Vector3 dir = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));    // 뻗는 쪽
            Vector3 side = new Vector3(-dir.z, 0, dir.x);                        // 잎의 옆쪽

            // 잎맥 곡선의 제어점 3개: 밑동 → 위로 → 끝에서 처짐
            Vector3 a = new Vector3(0, 0, 0);
            Vector3 g = (r * 0.35f) * dir + new Vector3(0, h * 1.3f, 0);
            Vector3 b = r * dir + new Vector3(0, h * 0.55f, 0);

            for (int j = 0; j <= segments; j++)
            {
                float t = (float)j / segments;
                Vector3 p = Bezier(a, g, b, t);

                // 잎의 폭: 줄기에서는 가늘고, 가운데가 넓고, 끝은 뾰족
                float s = Mathf.Max(0f, (t - 0.25f) / 0.75f);
                float w = 0.012f + leafWidth * 0.5f * Mathf.Sin(Mathf.PI * Mathf.Pow(s, 0.8f));
                if (j == segments) w = 0f;

                Vector3 up = new Vector3(0, w * 0.35f, 0);       // 양옆을 살짝 들어 V자로 접음
                int v = k * perLeaf + j * 3;
                vertices[v] = p - w * side + up;
                vertices[v + 1] = p;
                vertices[v + 2] = p + w * side + up;
                uv[v] = new Vector2(0, t);
                uv[v + 1] = new Vector2(0.5f, t);
                uv[v + 2] = new Vector2(1, t);

                if (j < segments)
                {
                    for (int c = 0; c < 2; c++)
                    {
                        int q = v + c;
                        triangles[n++] = q; triangles[n++] = q + 1; triangles[n++] = q + 3;
                        triangles[n++] = q + 1; triangles[n++] = q + 4; triangles[n++] = q + 3;
                    }
                }
            }
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    Vector3 Bezier(Vector3 a, Vector3 g, Vector3 b, float t)
    {
        Vector3 q1 = a + t * (g - a);
        Vector3 q2 = g + t * (b - g);
        return q1 + t * (q2 - q1);
    }
}
