using UnityEngine;
using UnityEngine.InputSystem;

public class Flips : MonoBehaviour
{
    public Rigidbody board;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Keyboard.current.enterKey.wasPressedThisFrame) 
        {
            ResetBoard();
        }
    }
    public void ResetBoard() 
    {
        board.angularVelocity = Vector3.zero;
        board.linearVelocity = Vector3.zero;
        board.rotation = Quaternion.identity;
    }

}
