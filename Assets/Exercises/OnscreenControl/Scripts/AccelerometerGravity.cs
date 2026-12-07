using UnityEngine;
using UnityEngine.InputSystem;

public class AccelerometerGravity : MonoBehaviour
{
    [SerializeField] float gravityStrength = 20f;
    [SerializeField] Rigidbody ball;
    [SerializeField] GroundCheck groundCheck;
    [SerializeField] float maxSpeed = 8f;
    [SerializeField] float damping = 1f;

    void OnEnable()
    {
        if (Accelerometer.current != null)
            InputSystem.EnableDevice(Accelerometer.current);
    }

    void OnDisable()
    {
        if (Accelerometer.current != null)
            InputSystem.DisableDevice(Accelerometer.current);
    }

    void Start()
    {
        ball.linearDamping = damping;   // ball.drag on older Unity
        ball.angularDamping = damping;  // ball.angularDrag on older Unity
    }

    void FixedUpdate()
    {
        if (Accelerometer.current == null) return;

        if (groundCheck.IsGrounded)
        {
            Vector3 accel = Accelerometer.current.acceleration.ReadValue();
            Vector3 gravity = new Vector3(accel.y, -1f, -accel.x).normalized;
            Physics.gravity = gravity * gravityStrength;
        }
        else
        {
            Physics.gravity = Vector3.down * gravityStrength;
        }

        if (ball.linearVelocity.magnitude > maxSpeed)   // ball.velocity on older Unity
            ball.linearVelocity = ball.linearVelocity.normalized * maxSpeed;
    }
}