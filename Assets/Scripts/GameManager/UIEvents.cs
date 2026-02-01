using UnityEngine;
using UnityEngine.UI;

public class UIEvents : MonoBehaviour
{
    public CameraManager camManager;
    public Movement mov;

    public GameObject OptionsPanel;
    private bool optionsOpen = false;
    public Slider SpeedSlider;


    public void ToggleOptionsPanel() 
    {
        if (OptionsPanel != null)
        {
            OptionsPanel.SetActive(!optionsOpen);
            optionsOpen = !optionsOpen;
        }
    }

    public void ChangeCameraMode(int mode) 
    {
        camManager.SetMode(mode);
    }
    public void SpeedSliderChanged() 
    {
        if (mov == null) 
        {
            return;
        }
        mov.SetSpeed(SpeedSlider.value);
    }
}
