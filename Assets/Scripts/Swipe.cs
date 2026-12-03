using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using Finger = UnityEngine.InputSystem.EnhancedTouch.Finger;

public class SwipeDetector : MonoBehaviour
{
    [SerializeField] private Rigidbody ball;
    [SerializeField] private GroundCheck groundCheck;
    [SerializeField] private float swipeBoost = 5f;
    [SerializeField] private float minSwipeDistance = 50f;
    [SerializeField] private float maxSwipeTime = 1f;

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

        Vector2 delta = touch.screenPosition - touch.startScreenPosition;
        double duration = touch.time - touch.startTime;

        if (delta.magnitude < minSwipeDistance || duration > maxSwipeTime) return;

        OnSwipe(delta.normalized);
    }

    private void OnSwipe(Vector2 direction)
    {
        if (!groundCheck.IsGrounded) return;

        Debug.Log("Swiped " + direction);

        Transform cam = Camera.main.transform;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 up    = Vector3.ProjectOnPlane(cam.up, Vector3.up).normalized;

        Vector3 boost = right * direction.x + up * direction.y;
        ball.AddForce(boost * swipeBoost, ForceMode.VelocityChange);
    }
}