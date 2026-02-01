using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleAnimation : MonoBehaviour
{
    public Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Keyboard.current.spaceKey.isPressed) 
        {
            StartJumpAnimation();
        }
    }

    public void StartJumpAnimation()
    {
        animator.SetTrigger("Jump");
    }

}
