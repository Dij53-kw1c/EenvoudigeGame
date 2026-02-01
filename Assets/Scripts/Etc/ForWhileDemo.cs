using UnityEngine;
public class ForWhileDemo : MonoBehaviour
{
    void Start()
    {
        Debug.Log("=== FOR LOOP DEMO START ===");

        // =========================
        // FOR LOOP
        // =========================

        // We gebruiken een for-loop als we WETEN hoe vaak iets moet gebeuren

        // int i = 0
        // → we maken een teller (i) en beginnen bij 0
        //
        // i < 5
        // → zolang i kleiner is dan 5 blijft de loop draaien
        //
        // i++
        // → na elke ronde verhogen we i met 1
        for (int i = 0; i < 5; i++)
        {
            // Deze regel wordt 5 keer uitgevoerd
            Debug.Log("For loop nummer: " + i);
        }

        Debug.Log("=== FOR LOOP DEMO KLAAR ===");
        Debug.Log(" ");
        Debug.Log("=== WHILE LOOP DEMO START ===");

        // =========================
        // WHILE LOOP
        // =========================

        // We gebruiken een while-loop als we NIET weten
        // hoe vaak iets moet gebeuren

        int teller = 0;
        // We maken zelf een teller
        // Bij een while-loop moet je dit altijd zelf doen

        // Zolang de conditie waar is, blijft de loop draaien
        while (teller < 5)
        {
            // Deze regel wordt elke ronde uitgevoerd
            Debug.Log("While loop teller: " + teller);

            // HEEL BELANGRIJK:
            // Zonder deze regel wordt de conditie nooit false
            // → oneindige loop → Unity bevriest
            teller++;
        }

        Debug.Log("=== WHILE LOOP DEMO KLAAR ===");
    }

    // =========================
    // BELANGRIJKE UNITY WAARSCHUWING
    // =========================

    /*
     * PAS OP MET WHILE-LOOPS IN UNITY!
     *
     * Unity werkt met FRAMES.
     * Alles in Start() en Update() moet snel klaar zijn.
     *
     * Een while-loop blokkeert het hele frame zolang
     * de conditie true is.
     *
     * Als de conditie NOOIT false wordt:
     * Unity Editor bevriest
     * Geen foutmelding
     * Alleen nog force quit
     *
     * Daarom:
     * Gebruik for-loops voor vaste herhalingen
     * Zorg dat een while-loop ALTIJD kan stoppen
     * Gebruik geen while-loop in Update()
     */
}
