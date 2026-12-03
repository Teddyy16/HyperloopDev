using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using Finger = UnityEngine.InputSystem.EnhancedTouch.Finger;

public class TapJump : MonoBehaviour
{
    [SerializeField] private Rigidbody ball;
    [SerializeField] private GroundCheck groundCheck;
    [SerializeField] private float jumpStrength = 6f;
    [SerializeField] private float maxTapDistance = 30f;  // pixels
    [SerializeField] private float maxTapTime = 0.25f;    // seconds
    [SerializeField] private bool requireGrounded = true;

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
        Touch.onFingerUp += OnFingerUp;
    }

    void OnDisable()
    {
        Touch.onFingerUp -= OnFingerUp;
        EnhancedTouchSupport.Disable();
    }

    private void OnFingerUp(Finger finger)
    {
        Touch touch = finger.currentTouch;

        float distance = (touch.screenPosition - touch.startScreenPosition).magnitude;
        double duration = touch.time - touch.startTime;

        if (distance > maxTapDistance || duration > maxTapTime) return;

        Jump();
    }

    private void Jump()
    {
        if (requireGrounded && !groundCheck.IsGrounded) return;

        Debug.Log("Jump");
        ball.AddForce(Vector3.up * jumpStrength, ForceMode.VelocityChange);
    }
}