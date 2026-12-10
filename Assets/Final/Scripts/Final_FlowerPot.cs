using System.Collections.Generic;
using UnityEngine;

// [기말] 코드 메시: 화분
// 바탕: S19_DiamondMesh_Faceted (삼각형마다 정점을 따로 두어 각지게 보이게 함)
// 다른 점: 정점을 손으로 적지 않고, 화분의 옆모습(반지름, 높이)을 반복문으로 한 바퀴 돌려 만듦
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_FlowerPot : MonoBehaviour
{
    [Header("바꾸면 형태가 바뀌는 값")]
    [Range(3, 32)] public int n = 10;                        // 몇 각형인지
    [Range(0.1f, 1f)] public float bottomRadius = 0.25f;     // 바닥 반지름
    [Range(0.1f, 1f)] public float topRadius = 0.4f;         // 입구 반지름
    [Range(0.2f, 2f)] public float height = 0.7f;            // 높이

    Mesh mesh;
    List<Vector3> vertices = new List<Vector3>();
    List<Vector2> uv = new List<Vector2>();
    List<int> triangles = new List<int>();

    void OnEnable()
    {
        mesh = new Mesh();
        mesh.name = "FlowerPot";
        GetComponent<MeshFilter>().mesh = mesh;
        BuildMesh();
    }

    // Inspector에서 값을 바꾸면 다시 만듦
    void OnValidate()
    {
        if (mesh != null) BuildMesh();
    }

    void BuildMesh()
    {
        vertices.Clear();
        uv.Clear();
        triangles.Clear();

        // 1. 화분의 옆모습: 바닥 가운데 → 몸통 → 테두리 → 안쪽 → 흙 가운데
        float rim = topRadius + 0.06f;   // 테두리는 몸통보다 조금 튀어나옴
        float[] r = { 0f, bottomRadius, topRadius, rim, rim, topRadius, topRadius, 0f };
        float[] y = { 0f, 0f, height * 0.75f, height * 0.75f, height, height, height * 0.9f, height * 0.9f };

        // 2. 옆모습을 n번 돌려 가며 면을 만듦
        float v0 = 0f;                                       // 텍스처의 세로 위치
        for (int j = 0; j < r.Length - 1; j++)               // 옆모습의 한 칸씩
        {
            float length = Vector2.Distance(new Vector2(r[j], y[j]), new Vector2(r[j + 1], y[j + 1]));
            float v1 = v0 + length;

            for (int i = 0; i < n; i++)                      // 한 바퀴
            {
                float u0 = (float)i / n;
                float u1 = (float)(i + 1) / n;

                Vector3 a = Point(r[j], y[j], u0);           // 아래 왼쪽
                Vector3 b = Point(r[j + 1], y[j + 1], u0);   // 위 왼쪽
                Vector3 c = Point(r[j + 1], y[j + 1], u1);   // 위 오른쪽
                Vector3 d = Point(r[j], y[j], u1);           // 아래 오른쪽

                // 텍스처가 옆으로 2번 반복되게 u에 2를 곱함
                Vector2 uvA = new Vector2(u0 * 2, v0);
                Vector2 uvB = new Vector2(u0 * 2, v1);
                Vector2 uvC = new Vector2(u1 * 2, v1);
                Vector2 uvD = new Vector2(u1 * 2, v0);

                // 사각형 한 칸 = 삼각형 2개 (반지름이 0인 가운데에서는 1개)
                if (r[j + 1] > 0) AddTriangle(a, b, c, uvA, uvB, uvC);
                if (r[j] > 0) AddTriangle(a, c, d, uvA, uvC, uvD);
            }
            v0 = v1;
        }

        // 3. 메시에 넣기
        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uv);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();    // 면마다 정점이 따로라서 각지게 보임
        mesh.RecalculateTangents();   // Normal Map을 쓰려면 필요함
        mesh.RecalculateBounds();
    }

    // 원 위의 한 점 (u: 0이면 시작, 1이면 한 바퀴)
    Vector3 Point(float radius, float y, float u)
    {
        float angle = u * 2f * Mathf.PI;
        return new Vector3(Mathf.Cos(angle) * radius, y, Mathf.Sin(angle) * radius);
    }

    // 삼각형 하나를 더함: 정점 3개를 항상 새로 만듦 (정점 분할)
    void AddTriangle(Vector3 p0, Vector3 p1, Vector3 p2, Vector2 t0, Vector2 t1, Vector2 t2)
    {
        int start = vertices.Count;
        vertices.Add(p0); vertices.Add(p1); vertices.Add(p2);
        uv.Add(t0); uv.Add(t1); uv.Add(t2);
        triangles.Add(start); triangles.Add(start + 1); triangles.Add(start + 2);
    }
}
