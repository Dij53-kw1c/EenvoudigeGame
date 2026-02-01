using UnityEngine;

public class CameraLookat : MonoBehaviour
{
    public Transform target;

    void LateUpdate()
    {
        if (target != null)
        {
            transform.LookAt(target);
        }
    }
}
