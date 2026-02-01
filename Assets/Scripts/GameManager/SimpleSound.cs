using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleSound : MonoBehaviour
{
    public AudioSource audioSource;

    void Update()
    {
        if (Keyboard.current.shiftKey.wasPressedThisFrame)
        {
            Debug.Log("Playing a sound");
            audioSource.Play();
        }
    }
}
