using UnityEngine;

// 매트리스와 쿠션 (장식용)
// 납작한 격자를 위아래 두 장 만들고, 가운데로 갈수록 볼록하게 부풀림
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_Cushion : MonoBehaviour
{
    public float width = 0.7f;        // 가로
    public float depth = 0.7f;        // 세로
    public float thickness = 0.28f;   // 두께
    [Range(0.05f, 1f)] public float roundness = 0.4f;   // 작으면 매트리스처럼 평평, 크면 쿠션처럼 볼록
    [Range(0f, 0.3f)] public float pinch = 0.1f;        // 변이 안으로 들어가 귀퉁이가 뾰족해지는 정도

    const int n = 24;   // 격자 칸 수
    Mesh mesh;

    void OnEnable()
    {
        mesh = new Mesh();
        mesh.name = "Cushion";
        GetComponent<MeshFilter>().mesh = mesh;
        BuildMesh();
    }

    void OnValidate()
    {
        if (mesh != null) BuildMesh();
    }

    void BuildMesh()
    {
        int count = n + 1;
        Vector3[] vertices = new Vector3[count * count * 2];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[n * n * 12];
        int t = 0;

        for (int side = 0; side < 2; side++)          // 0: 윗면, 1: 아랫면
        {
            int start = side * count * count;
            for (int j = 0; j < count; j++)
            {
                for (int i = 0; i < count; i++)
                {
                    // -1~1. 가장자리로 갈수록 점이 촘촘해지게 사인을 씀
                    float u = Mathf.Sin(((float)i / n - 0.5f) * Mathf.PI);
                    float v = Mathf.Sin(((float)j / n - 0.5f) * Mathf.PI);

                    // 가장자리에서 0, 가운데에서 1인 높이
                    float edge = Mathf.Max(0f, (1 - u * u) * (1 - v * v));
                    float h = Mathf.Pow(edge, roundness) * thickness * 0.5f;

                    float x = u * (1 - pinch * (1 - v * v)) * width * 0.5f;
                    float z = v * (1 - pinch * (1 - u * u)) * depth * 0.5f;

                    vertices[start + j * count + i] = new Vector3(x, side == 0 ? h : -h, z);
                    uv[start + j * count + i] = new Vector2((u + 1) * 0.5f, (v + 1) * 0.5f);
                }
            }

            for (int j = 0; j < n; j++)
            {
                for (int i = 0; i < n; i++)
                {
                    int a = start + j * count + i;
                    int b = a + 1;
                    int c = a + count;
                    int d = c + 1;
                    if (side == 0)
                    {
                        triangles[t++] = a; triangles[t++] = c; triangles[t++] = b;
                        triangles[t++] = b; triangles[t++] = c; triangles[t++] = d;
                    }
                    else   // 아랫면은 감는 순서를 반대로
                    {
                        triangles[t++] = a; triangles[t++] = b; triangles[t++] = c;
                        triangles[t++] = b; triangles[t++] = d; triangles[t++] = c;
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
}
