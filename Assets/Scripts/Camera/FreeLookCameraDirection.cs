using UnityEngine;

// 카메라 기준 수평방향 제공하는 클래스
public class FreeLookCameraDirection : MonoBehaviour, ICameraDirection
{
    // === 프로퍼티 ===
    // 카메라 앞 방향
    public Vector3 HorizontalForward
    {
        get
        {
            Vector3 forward = this.transform.forward;
            forward.y = 0f;
            return forward.normalized;
        }
    }

    // 카메라 오른쪽 방향
    public Vector3 HorizontalRight
    {
        get
        {
            Vector3 right = this.transform.right;
            right.y = 0f;
            return right.normalized;
        }
    }
}
