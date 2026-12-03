using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

namespace Exercise
{
    [RequireComponent(typeof(Rigidbody))]
    public class BallController : MonoBehaviour
    {
        private Rigidbody rb;
    
        [SerializeField, Tooltip("Apply reasonable torque strength")] private float torqueStrength;

        [SerializeField, Tooltip("Apply reasonable jump strength")] private float jumpStrength;
        [SerializeField, Tooltip("Multiplier fir")] private float jumpMultiplier = 3;
    
        [SerializeField, Tooltip("Pick the move action from Input Actions")] private InputActionReference move;
        [SerializeField, Tooltip("Pick the Jump action from Input Actions")] private InputActionReference jump;
        
        private Vector2 desiredDirection;
        private bool doJump;
        private bool isChargedJump;


        private void Start()
        {
            rb = GetComponent<Rigidbody>();
        }
        private void OnEnable()
        {
            jump.action.performed += Jump;
        }

        private void OnDisable()
        {
            jump.action.performed -= Jump;
        }
        
        private void Jump(InputAction.CallbackContext obj)
        {
            doJump = true;
            isChargedJump = obj.interaction is HoldInteraction;
        }

        private void Update()
        {
            desiredDirection = move.action.ReadValue<Vector2>();
        }
        
        void FixedUpdate()
        {
            Vector3 rollAxis = Vector3.Cross(
                Vector3.up, 
                new Vector3(desiredDirection.x, 0, desiredDirection.y)
            ) * torqueStrength;

            rb.AddTorque(rollAxis * Time.fixedDeltaTime, ForceMode.Impulse);
        
            if (doJump)
            {
                doJump = false;
                rb.AddForce(Vector3.up * (isChargedJump? jumpStrength * jumpMultiplier: jumpStrength), ForceMode.Impulse);
            }
        }
        
        private void OnDrawGizmos()
        {
            Vector3 torque = Vector3.Cross(
                Vector3.up, 
                new Vector3(desiredDirection.x, 0, desiredDirection.y)
            ) * torqueStrength;
        
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 3);

            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, transform.position + new Vector3(desiredDirection.x, 0, desiredDirection.y) * 3);

            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + torque * 3);
        }
    }
}
