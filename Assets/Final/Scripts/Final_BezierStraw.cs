using UnityEngine;

// 베지어 곡선을 따라 휘어진 빨대
// 곡선 위의 점마다 작은 원을 하나씩 두고, 원들을 이어 관을 만듦
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_BezierStraw : MonoBehaviour
{
    [Header("곡선의 제어점 4개")]
    public Vector2 a = new Vector2(0f, 0.16f);
    public Vector2 g1 = new Vector2(0.03f, 0.36f);
    public Vector2 g2 = new Vector2(0.04f, 0.38f);
    public Vector2 b = new Vector2(0.14f, 0.38f);

    public float radius = 0.009f;              // 빨대 굵기
    [Range(2, 40)] public int segments = 20;
    [Range(3, 24)] public int sides = 12;

    Mesh mesh;

    void OnEnable()
    {
        mesh = new Mesh();
        mesh.name = "BezierStraw";
        GetComponent<MeshFilter>().mesh = mesh;
        BuildMesh();
    }

    void OnValidate()
    {
        if (mesh != null) BuildMesh();
    }

    void BuildMesh()
    {
        Vector3[] vertices = new Vector3[(segments + 1) * sides];
        for (int j = 0; j <= segments; j++)
        {
            float t = (float)j / segments;
            Vector2 center = Bezier(t);                                // 원의 가운데
            Vector2 dir = Bezier(t + 0.01f) - Bezier(t - 0.01f);       // 곡선이 나아가는 쪽
            float length = Mathf.Sqrt(dir.x * dir.x + dir.y * dir.y);
            Vector2 side = new Vector2(-dir.y / length, dir.x / length);   // 나아가는 쪽에 수직

            for (int i = 0; i < sides; i++)
            {
                float angle = 2f * Mathf.PI * i / sides;
                float c = Mathf.Cos(angle) * radius;
                float s = Mathf.Sin(angle) * radius;
                vertices[j * sides + i] = new Vector3(center.x + side.x * c, center.y + side.y * c, s);
            }
        }

        int[] triangles = new int[segments * sides * 6];
        int n = 0;
        for (int j = 0; j < segments; j++)
        {
            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                int p0 = j * sides + i;
                int p1 = j * sides + next;
                int p2 = p0 + sides;
                int p3 = p1 + sides;
                triangles[n++] = p0; triangles[n++] = p3; triangles[n++] = p2;
                triangles[n++] = p0; triangles[n++] = p1; triangles[n++] = p3;
            }
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    // De Casteljau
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
