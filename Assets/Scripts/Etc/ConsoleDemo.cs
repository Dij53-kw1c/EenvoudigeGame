using UnityEngine;

public class ConsoleDemo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Debug.Log gebruik je om normale informatie te tonen
        // Bijvoorbeeld om te checken OF code wordt uitgevoerd
        Debug.Log("Debug.Log → gebruik je voor algemene informatie tijdens het debuggen");

        // Debug.LogWarning gebruik je om te waarschuwen dat er iets niet ideaal is
        // De game draait nog wel door
        Debug.LogWarning("Debug.LogWarning → gebruik je voor waarschuwingen (game kan nog doorgaan)");

        // Debug.LogError gebruik je om fouten te tonen
        // Dit betekent meestal dat er echt iets misgaat
        Debug.LogError("Debug.LogError → gebruik je voor fouten die opgelost moeten worden");
    }
}
