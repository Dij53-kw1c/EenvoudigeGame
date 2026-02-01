using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public CameraFollow follow;
    public CameraFirtstPerson person;
    public CameraTopDown topdown;
    public CameraLookat lookat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void SetMode(int mode) 
    {
        if (mode == 0)
        {
            follow.enabled = true;
            person.enabled = false;
            topdown.enabled = false;
            lookat.enabled = false;
        }
        else if (mode == 1)
        {
            follow.enabled = false;
            person.enabled = true;
            topdown.enabled = false;
            lookat.enabled = false;
        }
        else if (mode == 2)
        {
            follow.enabled = false;
            person.enabled = false;
            topdown.enabled = true;
            lookat.enabled = false;
        }
        else if (mode == 3)
        {
            follow.enabled = false;
            person.enabled = false;
            topdown.enabled = false;
            lookat.enabled = true;
        }
    }
}
