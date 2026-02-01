using UnityEngine;
using UnityEngine.InputSystem;

public class SkyboxChanger : MonoBehaviour
{
    public Material daySkybox;
    public Material nightSkybox;

    void Update()
    {
        if (Keyboard.current.nKey.isPressed)
        {
            RenderSettings.skybox = daySkybox;
        }

        if (Keyboard.current.mKey.isPressed)
        {
            RenderSettings.skybox = nightSkybox;
        }
    }
}
