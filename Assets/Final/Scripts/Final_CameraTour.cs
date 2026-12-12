using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;

// [기말] ⑥ 카메라 경로: Spline을 따라 움직이며, 요구 항목들을 차례로 바라보는 카메라
// 바탕: S22 (Spline Animate + S22_LookAtTarget)
// 다른 점: 1) 경로 위치를 코드에서 직접 계산 (spline의 t 지점 + 눈높이)
//          2) 한 물체만 보지 않고, 진행 비율에 따라 바라볼 물체를 차례로 바꿈 (부드럽게 넘어감)
//          3) C 키로 걷기(player) ↔ 카메라 투어를 바꿈
[RequireComponent(typeof(Camera))]
public class Final_CameraTour : MonoBehaviour
{
    public SplineContainer path;          // 직접 그린 경로
    public float duration = 40f;          // 한 바퀴에 걸리는 초
    public float eyeHeight = 1.3f;        // 경로(바닥)에서 올린 눈높이
    public Transform[] lookTargets;       // 차례로 바라볼 물체들
    [Range(0f, 0.9f)] public float hold = 0.5f;   // 한 물체를 바라보며 머무는 비율 (클수록 오래 봄)
    public GameObject player;             // 걷기용 player (투어 중에는 끔)

    bool touring;
    float time;
    Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        SetTour(false);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
            SetTour(!touring);
        if (!touring || path == null) return;

        // 1) 위치: 경로 전체를 1로 볼 때 t 지점 (S22의 "t 지점"과 같은 개념)
        time += Time.deltaTime;
        float t = Mathf.Repeat(time / duration, 1f);
        Vector3 ground = path.EvaluatePosition(t);
        transform.position = ground + Vector3.up * eyeHeight;

        // 2) 바라보기: t에 따라 targets[i]에서 targets[i+1]로 넘어감
        if (lookTargets == null || lookTargets.Length == 0) return;
        Vector3 target = LookPoint(lookTargets[0]);
        if (lookTargets.Length > 1)
        {
            float k = t * (lookTargets.Length - 1);
            int i = Mathf.Min(Mathf.FloorToInt(k), lookTargets.Length - 2);
            float f = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(hold, 1f, k - i));   // 앞부분은 머물고, 남은 시간에 다음 물체로 넘어감
            target = Vector3.Lerp(LookPoint(lookTargets[i]), LookPoint(lookTargets[i + 1]), f);
        }
        Quaternion want = Quaternion.LookRotation(target - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, want, 3f * Time.deltaTime);
    }

    // 바라볼 점: 기준점 대신 물체 몸통의 한가운데 (커튼처럼 기준점이 맨 위에 있는 물체도 가운데를 봄)
    Vector3 LookPoint(Transform t)
    {
        Renderer r = t.GetComponent<Renderer>();
        return r != null ? r.bounds.center : t.position;
    }

    void SetTour(bool on)
    {
        touring = on;
        time = 0f;
        cam.enabled = on;
        if (player != null) player.SetActive(!on);
    }
}
