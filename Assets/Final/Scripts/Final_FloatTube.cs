using UnityEngine;

// 물에 동동 뜬 튜브
// 1) 반복문으로 도넛(토러스) 메시를 만들고, 칸마다 빨강/흰색 재질을 번갈아 줌
// 2) 매 프레임 이동 행렬 T와 회전 행렬 R을 Matrix4x4로 곱해(M = T × R) 정점에 직접 적용
//    → 위아래로 출렁이면서(이동) 살짝 기울고 천천히 돎(회전)
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_FloatTube : MonoBehaviour
{
    [Header("모양")]
    public float radius = 0.45f;              // 도넛 가운데에서 튜브 중심까지
    public float thickness = 0.15f;           // 튜브 굵기 (반지름)
    [Range(8, 64)] public int ringSegments = 32;
    [Range(4, 24)] public int tubeSegments = 12;
    [Range(2, 16)] public int stripes = 8;    // 줄무늬 수 (짝수)

    [Header("움직임")]
    public float bobHeight = 0.05f;           // 위아래로 출렁이는 높이
    public float bobSpeed = 1.6f;
    public float tilt = 6f;                   // 기울어지는 각도
    public float spin = 8f;                   // 초당 도는 각도

    Mesh mesh;
    Vector3[] baseVertices;                   // 움직이기 전 원래 정점
    Vector3[] moved;

    void OnEnable()
    {
        mesh = new Mesh();
        mesh.name = "FloatTube";
        GetComponent<MeshFilter>().mesh = mesh;
        BuildMesh();
    }

    void OnValidate()
    {
        if (mesh != null) BuildMesh();
    }

    void BuildMesh()
    {
        int countU = ringSegments + 1;
        int countV = tubeSegments + 1;
        baseVertices = new Vector3[countU * countV];
        Vector2[] uv = new Vector2[baseVertices.Length];

        for (int i = 0; i < countU; i++)
        {
            float u = (float)i / ringSegments * 2f * Mathf.PI;     // 큰 원을 도는 각도
            for (int j = 0; j < countV; j++)
            {
                float v = (float)j / tubeSegments * 2f * Mathf.PI; // 튜브 단면을 도는 각도
                float r = radius + thickness * Mathf.Cos(v);
                baseVertices[i * countV + j] = new Vector3(
                    r * Mathf.Cos(u),
                    thickness * Mathf.Sin(v) + thickness * 0.4f,   // 물 위로 조금 떠 있게
                    r * Mathf.Sin(u));
                uv[i * countV + j] = new Vector2((float)i / ringSegments, (float)j / tubeSegments);
            }
        }

        // 줄무늬: 큰 원을 stripes칸으로 나눠, 칸 번호가 짝수면 0번(빨강), 홀수면 1번(흰색) 서브메시
        var red = new System.Collections.Generic.List<int>();
        var white = new System.Collections.Generic.List<int>();
        for (int i = 0; i < ringSegments; i++)
        {
            var list = (i * stripes / ringSegments) % 2 == 0 ? red : white;
            for (int j = 0; j < tubeSegments; j++)
            {
                int a = i * countV + j, b = a + 1, c = a + countV, d = c + 1;
                list.Add(a); list.Add(b); list.Add(c);
                list.Add(b); list.Add(d); list.Add(c);
            }
        }

        moved = new Vector3[baseVertices.Length];
        mesh.Clear();
        mesh.vertices = baseVertices;
        mesh.uv = uv;
        mesh.subMeshCount = 2;
        mesh.SetTriangles(red, 0);
        mesh.SetTriangles(white, 1);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    void Update()
    {
        if (mesh == null || baseVertices == null) return;
        float t = Time.time;

        // 이동 행렬 T: 위아래로 출렁임
        Matrix4x4 T = Matrix4x4.Translate(new Vector3(0, Mathf.Sin(t * bobSpeed) * bobHeight, 0));
        // 회전 행렬 R: 물결에 앞뒤·좌우로 기울고, 천천히 돎
        Matrix4x4 R = Matrix4x4.Rotate(Quaternion.Euler(
            Mathf.Sin(t * 0.9f) * tilt, t * spin, Mathf.Cos(t * 0.7f) * tilt));
        // 합성: 먼저 돌리고(R) 그다음 옮김(T)
        Matrix4x4 M = T * R;

        for (int k = 0; k < baseVertices.Length; k++)
            moved[k] = M.MultiplyPoint3x4(baseVertices[k]);

        mesh.vertices = moved;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}
