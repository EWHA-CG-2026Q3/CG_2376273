using UnityEngine;

// [기말] ⑥ 곡면 메시: 바람에 살랑이는 커튼
// 바탕: S23_BilinearPatch_Finish (격자) + S22_Curve_Finish (De Casteljau)
// 다른 점: 1) 곧은 변 대신 곡선 두 개(위, 아래) 사이를 채움
//          2) 아래 곡선의 제어점이 시간에 따라 움직임
//          3) 사인으로 주름을 더함
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_Curtain : MonoBehaviour
{
    [Header("크기")]
    public float width = 1.2f;
    public float height = 2f;
    [Tooltip("0이면 일자, 클수록 아래쪽이 왼쪽으로 모임")]
    [Range(0f, 0.9f)] public float gather = 0.5f;

    [Header("격자 칸 수")]
    [Range(4, 60)] public int uSegments = 40;
    [Range(2, 30)] public int vSegments = 12;

    [Header("바람")]
    public float windPower = 0.35f;   // 얼마나 크게 흔들리는지
    public float windSpeed = 1.5f;    // 얼마나 빨리 흔들리는지

    [Header("주름")]
    [Range(0, 12)] public int foldCount = 6;
    public float foldDepth = 0.04f;

    Mesh mesh;

    void OnEnable()
    {
        mesh = new Mesh();
        mesh.name = "Curtain";
        GetComponent<MeshFilter>().mesh = mesh;
    }

    void Update()
    {
        BuildMesh();
    }

    void BuildMesh()
    {
        // 1. 바람: 시간에 따라 앞뒤로 움직이는 값
        float wind = Mathf.Sin(Time.time * windSpeed) * windPower;

        // 2. 위 곡선의 제어점 3개 (봉에 걸려 있어 움직이지 않음)
        Vector3 topA = new Vector3(0, 0, 0);
        Vector3 topG = new Vector3(width * 0.5f, -0.15f, 0);      // 안내 점: 가운데가 살짝 처짐
        Vector3 topB = new Vector3(width, 0, 0);

        // 3. 아래 곡선의 제어점 3개 (바람에 따라 움직임)
        Vector3 bottomA = new Vector3(0, -height, wind * 0.3f);
        float bottomWidth = width * (1 - gather);   // 아래쪽 폭: gather가 클수록 왼쪽으로 모임
        Vector3 bottomG = new Vector3(bottomWidth * 0.5f, -height, wind * 2f);   // 안내 점: 가장 크게 움직임
        Vector3 bottomB = new Vector3(bottomWidth, -height, wind * 0.3f);

        // 4. 점 찍기
        int uCount = uSegments + 1;
        int vCount = vSegments + 1;
        Vector3[] vertices = new Vector3[uCount * vCount];
        Vector2[] uv = new Vector2[vertices.Length];

        for (int j = 0; j < vCount; j++)
        {
            float v = (float)j / vSegments;          // 0이면 위, 1이면 아래
            for (int i = 0; i < uCount; i++)
            {
                float u = (float)i / uSegments;      // 0이면 왼쪽, 1이면 오른쪽

                Vector3 top = Curve(topA, topG, topB, u);              // 위 곡선의 u 지점
                Vector3 bottom = Curve(bottomA, bottomG, bottomB, u);  // 아래 곡선의 u 지점
                Vector3 p = PointOnSegment(top, bottom, v);            // 둘을 이은 선분의 v 지점

                p.z += Mathf.Sin(u * foldCount * 2f * Mathf.PI) * foldDepth;   // 주름

                int index = j * uCount + i;
                vertices[index] = p;
                uv[index] = new Vector2(u, 1 - v);
            }
        }

        // 5. 점 잇기 (S23과 같은 방법, v가 아래로 커지므로 감는 순서만 반대)
        int[] triangles = new int[uSegments * vSegments * 6];
        int t = 0;
        for (int j = 0; j < vSegments; j++)
        {
            for (int i = 0; i < uSegments; i++)
            {
                int a = j * uCount + i;
                int b = a + 1;
                int c = a + uCount;
                int d = c + 1;
                triangles[t++] = a; triangles[t++] = b; triangles[t++] = c;
                triangles[t++] = b; triangles[t++] = d; triangles[t++] = c;
            }
        }

        // 6. 메시에 넣기
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    // De Casteljau: 제어점 3개(A, 안내 점 G, B)로 만든 곡선의 t 지점
    Vector3 Curve(Vector3 a, Vector3 g, Vector3 b, float t)
    {
        Vector3 q1 = PointOnSegment(a, g, t);
        Vector3 q2 = PointOnSegment(g, b, t);
        return PointOnSegment(q1, q2, t);
    }

    // 선분 ab의 t 지점
    Vector3 PointOnSegment(Vector3 a, Vector3 b, float t)
    {
        return a + t * (b - a);
    }
}
