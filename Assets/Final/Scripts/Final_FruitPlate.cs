using UnityEngine;

// 접시에 붙이면, 자식(과일 조각)들을 가운데를 향해 동그랗게 늘어놓음
[ExecuteAlways]
public class Final_FruitPlate : MonoBehaviour
{
    [Range(0f, 0.5f)] public float radius = 0.27f;   // 접시 가운데에서 떨어진 거리
    public float lift = 0.01f;                       // 접시에서 살짝 띄우는 높이

    void OnEnable()
    {
        Arrange();
    }

    void OnValidate()
    {
        Arrange();
    }

    void Arrange()
    {
        int count = transform.childCount;
        for (int i = 0; i < count; i++)
        {
            // i번째 조각의 각도: 한 바퀴(360도)를 조각 수로 나눔
            Quaternion turn = Quaternion.Euler(0, 360f * i / count, 0);
            Transform piece = transform.GetChild(i);
            piece.localPosition = turn * new Vector3(0, lift, -radius);   // 앞쪽 점을 각도만큼 돌림
            piece.localRotation = turn;                                  // 뾰족한 끝이 가운데를 향함
            piece.localScale = Vector3.one;
        }
    }
}
