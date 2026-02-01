using Unity.VisualScripting;
using UnityEngine;

public class Rock : MonoBehaviour
{
    public GameLogic logic;

    public GameObject spawner;
    private Rockspawner rs;

    public GameObject spawnParticle;

    public void Awake()
    {
        if (spawnParticle != null)
        {
            Instantiate(spawnParticle, this.transform);
        }
    }

    public void Start()
    {
        if (spawner != null)
        {
            rs = spawner.GetComponent<Rockspawner>();
        }
        else
        {
            rs = FindFirstObjectByType<Rockspawner>();
        }
        if (rs == null)
        {
            Debug.LogWarning("Geen Rockspawner gevonden!");
        }

        if (logic == null)
        {
            logic = FindFirstObjectByType<GameLogic>();
        }
        else
        {
            Debug.LogWarning("Geen Rockspawner gevonden!");
        }
    }
    public void Pickup() 
    {
        logic.AddScore(1);
        if(rs == null) return;
        rs.StartCoroutine("SpawnRock");
        Destroy(this.gameObject);
    }
}
