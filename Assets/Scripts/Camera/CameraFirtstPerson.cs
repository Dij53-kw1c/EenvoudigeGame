using UnityEngine;

public class CameraFirtstPerson : MonoBehaviour
{
    public Transform player;

    void LateUpdate()
    {
        if (player != null)
        {
            transform.position = player.position;
            transform.rotation = player.rotation;
        }
    }
}
