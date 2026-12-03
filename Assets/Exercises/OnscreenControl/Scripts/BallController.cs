using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

namespace Exercise
{
    /// <summary>
    /// Control a ball
    /// - rotate using AddTorque
    /// - jump using AddForce
    /// </summary>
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


        /// <summary>
        /// Initialize
        /// - get a hold of the RigidBody component
        /// </summary>
        private void Start()
        {
            rb = GetComponent<Rigidbody>();
        }
        
        /// <summary>
        /// Enable
        /// - listen for the 'Jump' action
        /// </summary>
        private void OnEnable()
        {
            // ToDo: Add listener (a function to yet create, see further down) to the performed event of the jump action
            jump.action.performed += Jump;
        }

        /// <summary>
        /// Disable
        /// - no longer listen to the 'Jump' action
        /// </summary>
        private void OnDisable()
        {
            // ToDo: remove the listener from the action again (clean up) 
            jump.action.performed -= Jump;
        }
        
        // ToDo: create the listener for the jump action being performed.
        //       In the listener method set the boolean 'doJump' to true if the input took place.
        private void Jump(InputAction.CallbackContext obj)
        {
            doJump = true;
            isChargedJump = obj.interaction is HoldInteraction;
        }

        /// <summary>
        /// Read the inputs (Jump and Move) and set variables to use in Fixed Update
        /// </summary>
        private void Update()
        {
            // ToDo: Read the input on the move Action and store in 'desiredDirection'
            desiredDirection = move.action.ReadValue<Vector2>();
        }
        
        /// <summary>
        /// move the ball according to the provided input
        /// - Rotate using AddTorque
        /// - Jump using AddForce
        /// </summary>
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
        
        /// <summary>
        /// Visualize the three axes involved in the system
        /// </summary>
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
