using UnityEngine;

public class FreeLookCameraDirection : MonoBehaviour, ICameraDirection
{
    public Vector3 HorizontalFront
    {
        get
        {
            Vector3 front = this.transform.forward.normalized;
            front.y = 0f;
            return front.normalized;
        }
    }

    public Vector3 HorizontalRight
    {
        get
        {
            Vector3 right = this.transform.right.normalized;
            right.y = 0f;
            return right.normalized;
        }
    }

}
