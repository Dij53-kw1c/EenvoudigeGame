using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{

    /*
     * VOOR DEZE UI WERKT, MOET JE HET VOLGENDE IN DE SCENE TOEVOEGEN:
     * 
     * 1. Maak een Canvas aan:
     *    - Rechtsklik in de Hierarchy → UI → Canvas
     *    - Canvas Render Mode: Screen Space - Overlay
     * 
     * 2. Stel de Canvas Scaler goed in (voor responsive UI):
     *    - UI Scale Mode: Scale With Screen Size
     *    - Reference Resolution: 1920 x 1080
     *    - Screen Match Mode: Match Width Or Height
     *    - Match: 0.5
     * 
     * 3. Voeg twee TextMeshPro - Text (UI) elementen toe aan het Canvas:
     *    - Eén voor WallUI
     *    - Eén voor RockUI
     * 
     * 4. Voeg dit UIManager script toe aan een leeg GameObject (bijv. "UIManager")
     * 
     * 5. Sleep de TextMeshProUGUI objecten vanuit de Hierarchy
     *    naar de WallUI en RockUI velden in de Inspector
     */

    public TextMeshProUGUI WallUI;
    public TextMeshProUGUI RockUI;
    public TextMeshProUGUI TimeText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(WallUI != null)
        SetWallText(0);
        if(RockUI != null)
        SetRockText("No rocks hit");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetWallText(int wallText) 
    {
        WallUI.text = "Walls hit: " + wallText.ToString();
    }
    public void SetRockText(string rockText)
    {
        RockUI.text = rockText;
    }
    public void SetRockText(int score, int scoreToWin)
    {
        RockUI.text = "Score: " + score + " / " + scoreToWin;
    }

    public void SetTimeText(float time)
    {
        int seconds = Mathf.CeilToInt(time);
        TimeText.text = "Time: " + seconds;
    }
}
