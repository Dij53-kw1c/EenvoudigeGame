using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    // De Start functie wordt maar een keer uitgevoerd als het script wordt opgestart
    void Start()
    {

    }

    // De Update wordt ieder frame uitgevoerd
    void Update()
    {
        //DIT IS DE SIMPELE VARIANT
        if (Keyboard.current.aKey.isPressed)
        {
            Debug.Log("A");
        }
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            Debug.Log("s");
        }
        if (Keyboard.current.dKey.wasReleasedThisFrame)
        {
            Debug.Log("d");
        }

        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                Debug.Log("LMB released");
            }
            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                Debug.Log("RMB Pressed THIS Frame");
            }
            if (Mouse.current.scroll.IsPressed())
            {
                Debug.Log("Scrollwheel Rolled");
            }
        }

        // EXTRA: WAAR OP HET SCHERM IS GEKLIKT?
        if (Pointer.current != null)
        {
            if (Pointer.current.press.wasReleasedThisFrame)
            {
                Vector2 screenPos = Pointer.current.position.ReadValue();
                Debug.Log("Klik op schermpositie (pixels): " + screenPos);

                // Optioneel: omzetten naar wereldpositie
                if (Camera.main != null)
                {
                    float zDistance = -Camera.main.transform.position.z;
                    Vector3 worldPos = Camera.main.ScreenToWorldPoint(
                        new Vector3(screenPos.x, screenPos.y, zDistance)
                    );

                    Debug.Log("Klik wereldpositie: " + worldPos);
                }
            }
        }

        //VERDIEPING: INPUT ACTIONS
        //DIT IS HOE HET DOOR UNITY IS BEDOELD (PROFESSIONELE MANIER)
        //DIT GAAN WIJ NIET UITLEGGEN OMDAT HET NOG TE COMPLEX IS VOOR HET OVERGROTE DEEL VAN DE STUDENTEN
    }
}