using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    // Rigidbody van de speler (physics)
    public Rigidbody speler;

    // BEWEGING
    public float acceleration = 12f;   // W = vooruit
    public float brakeStrength = 18f;  // S = remmen
    public float turnSpeed = 120f;     // A/D = draaien
    public float maxSpeed = 10f;       // topsnelheid

    // SPRINGEN
    public float jumpForce = 6f;
    public float rayLength = 2.0f;
    public bool isGrounded;

    void Start()
    {
        // Automatisch Rigidbody pakken als die niet is ingevuld
        if (speler == null)
        {
            speler = GetComponent<Rigidbody>();
        }
    }

    void FixedUpdate()
    {
        if (speler == null) return;

        // GROUND CHECK
        isGrounded = Physics.Raycast(
            transform.position,
            Vector3.down,
            rayLength
        );

        // INPUT
        float turnInput = 0f;
        float throttle = 0f;
        bool braking = false;
        bool jumpPressed = false;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                turnInput -= 1f;
            }

            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                turnInput += 1f;
            }
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            {
                throttle = 1f;
            }
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            {
                braking = true;
            }
            if (Keyboard.current.spaceKey.isPressed)
            {
                jumpPressed = true;
            }
        }
        // ROTATIE
        if (turnInput != 0f)
        {
            float turnAmount = turnInput * turnSpeed * Time.fixedDeltaTime;
            Quaternion turnRotation = Quaternion.Euler(0f, turnAmount, 0f);
            speler.MoveRotation(speler.rotation * turnRotation);
        }

        // VOORUIT
        if (throttle > 0f)
        {
            speler.AddForce(transform.forward * acceleration, ForceMode.Acceleration);
        }

        // AFREMMEN
        if (braking)
        {
            Vector3 horizontalVelocity = new Vector3(
                speler.linearVelocity.x,
                0f,
                speler.linearVelocity.z
            );

            if (horizontalVelocity.sqrMagnitude > 0.01f)
            {
                Vector3 brakeForce = -horizontalVelocity.normalized * brakeStrength;
                speler.AddForce(brakeForce, ForceMode.Acceleration);
            }
        }

        // SPRINGEN
        if (jumpPressed && isGrounded)
        {
            Vector3 v = speler.linearVelocity;
            speler.linearVelocity = new Vector3(v.x, 0f, v.z);
            speler.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        // MAX SNELHEID
        Vector3 currentVelocity = speler.linearVelocity;
        Vector3 horizontal = new Vector3(currentVelocity.x, 0f, currentVelocity.z);

        if (horizontal.magnitude > maxSpeed)
        {
            Vector3 limited = horizontal.normalized * maxSpeed;
            speler.linearVelocity = new Vector3(limited.x, currentVelocity.y, limited.z);
        }
    }

    public void SetSpeed(float speed) 
    {
        maxSpeed = speed;
    }
}
