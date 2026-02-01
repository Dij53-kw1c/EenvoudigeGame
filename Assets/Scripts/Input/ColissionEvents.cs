using TMPro.EditorUtilities;
using UnityEngine;

public class ColissionEvents : MonoBehaviour
{
    public GameLogic logic;
    public UIManager UI;
    private int wallCount = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        

        if (other.CompareTag("Rock"))
        {
            Debug.Log("Steen geraakt!");
            if (UI != null) 
            {
                UI.SetRockText("Rocks Picked up:" + logic.CheckScore());
            }
            if (other.gameObject.GetComponent<Rock>() != null) 
            {
                other.gameObject.GetComponent<Rock>().Pickup();
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            wallCount++;
            Debug.Log("Muur geraakt!");
            if (UI != null) 
            {
                UI.SetWallText(wallCount);
            }
        }
    }
}
