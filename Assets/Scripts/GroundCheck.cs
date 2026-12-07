using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [SerializeField] private float checkDistance = 0.6f; // a bit more than the ball's radius
    [SerializeField] private LayerMask groundLayers = ~0; // everything by default

    public bool IsGrounded { get; private set; }

    void FixedUpdate()
    {
        IsGrounded = Physics.Raycast(
            transform.position, Vector3.down, checkDistance,
            groundLayers, QueryTriggerInteraction.Ignore);
    }
}