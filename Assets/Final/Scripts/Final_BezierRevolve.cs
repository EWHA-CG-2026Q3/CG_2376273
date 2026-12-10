using UnityEngine;

// 베지어 곡선을 축 둘레로 한 바퀴 돌려 만든 회전 곡면 (코코넛)
// 바탕: S22_Curve_Finish의 De Casteljau
// 다른 점: 곡선을 선으로 그리지 않고, 옆모습으로 삼아 반복문으로 돌려 메시를 만듦
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_BezierRevolve : MonoBehaviour
{
    [Header("옆모습 곡선의 제어점 4개 (x: 축에서의 거리, y: 높이)")]
    public Vector2 a = new Vector2(0.03f, 0f);
    public Vector2 g1 = new Vector2(0.17f, -0.01f);
    public Vector2 g2 = new Vector2(0.16f, 0.2f);
    public Vector2 b = new Vector2(0.085f, 0.2f);

    [Header("나누는 수")]
    [Range(2, 40)] public int segments = 20;   // 곡선을 몇 칸으로
    [Range(3, 60)] public int sides = 32;      // 한 바퀴를 몇 칸으로

    Mesh mesh;

    void OnEnable()
    {
        mesh = new Mesh();
        mesh.name = "BezierRevolve";
        GetComponent<MeshFilter>().mesh = mesh;
        BuildMesh();
    }

    void OnValidate()
    {
        if (mesh != null) BuildMesh();
    }

    void BuildMesh()
    {
        // 1. 점 찍기: 곡선 위의 점을 구하고, 그 점을 한 바퀴 돌림
        Vector3[] vertices = new Vector3[(segments + 1) * sides];
        for (int j = 0; j <= segments; j++)
        {
            Vector2 p = Bezier((float)j / segments);      // 옆모습 곡선 위의 점
            for (int i = 0; i < sides; i++)
            {
                float angle = 2f * Mathf.PI * i / sides;
                vertices[j * sides + i] = new Vector3(Mathf.Cos(angle) * p.x, p.y, Mathf.Sin(angle) * p.x);
            }
        }

        // 2. 점 잇기: 사각형 한 칸을 삼각형 2개로
        int[] triangles = new int[segments * sides * 6];
        int t = 0;
        for (int j = 0; j < segments; j++)
        {
            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;               // 마지막 칸은 처음과 이어짐
                int p0 = j * sides + i;
                int p1 = j * sides + next;
                int p2 = p0 + sides;
                int p3 = p1 + sides;
                triangles[t++] = p0; triangles[t++] = p2; triangles[t++] = p3;
                triangles[t++] = p0; triangles[t++] = p3; triangles[t++] = p1;
            }
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    // De Casteljau: 이웃한 점을 잇는 선분의 t 지점 찍기를, 점이 하나 남을 때까지 되풀이함
    Vector2 Bezier(float t)
    {
        Vector2 q1 = PointOnSegment(a, g1, t);
        Vector2 q2 = PointOnSegment(g1, g2, t);
        Vector2 q3 = PointOnSegment(g2, b, t);
        Vector2 r1 = PointOnSegment(q1, q2, t);
        Vector2 r2 = PointOnSegment(q2, q3, t);
        return PointOnSegment(r1, r2, t);
    }

    Vector2 PointOnSegment(Vector2 p, Vector2 q, float t)
    {
        return p + t * (q - p);
    }
}
