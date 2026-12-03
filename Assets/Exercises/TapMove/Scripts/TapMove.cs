using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

namespace Exercises.TapMove.Scripts
{
    /// <summary>
    /// Demonstrates both Tap and Hold interaction
    /// Requirement: An action in the Input Action asset to have those to interactions.
    /// </summary>
    public class TapMove : MonoBehaviour
    {
        [SerializeField] private LayerMask layerMask;
    
        [SerializeField] private NavMeshAgent agent;

        [SerializeField, Tooltip("Pick the Tap/Hold action")] private InputActionReference tapReference;

        /// <summary>
        /// Add listeners for the started, canceled and performed events of the tap action
        /// </summary>
        private void OnEnable()
        {
            // ToDo: Add listeners for the appropriate input events (started, canceled and/or performed)
        }

        /// <summary>
        /// Clear listeners for the started, canceled and performed events of the tap action
        /// </summary>
        private void OnDisable()
        {
            // ToDo: Remove listeners for the appropriate input events (started, canceled and/or performed)
        }

        #region Input Action Event Listeners

        // ToDo: Add the actual listeners here 
        
        /// <summary>
        /// Place the VFX where the player taps / starts to hold
        /// </summary>
        /// <param name="obj"></param>
        private void TapOnStarted(InputAction.CallbackContext obj)
        {
            Debug.Log("Started");
        }

        private void TapOnCancelled(InputAction.CallbackContext obj)
        {
            Debug.Log("Canceled");
        }
    
        /// <summary>
        /// The most important stuff happens here
        /// Check if the tap/hold was on the traversable (Nav mesh) parts of the world
        /// GetFloorPos() will tell you (see below)
        /// if so, check if the interaction was either HoldInteraction or TapInteraction
        /// act depending on that condition 
        /// </summary>
        /// <param name="obj"></param>
        private void TapOnPerformed(InputAction.CallbackContext obj)
        {
            // ToDo: Call GetFloorPos with an Vector3 out parameter
            //       if the function returns true, send the navmesh agent to the position of the Vector3
            //       improve by checking for HoldInteraction; if that is used by the player, Warp the agent to the position
        }
        #endregion
        
        

        /// <summary>
        /// Get the point on the floor (Actually Layer Traversable...) where the player tapped or held
        /// </summary>
        /// <param name="pos">The vector that will contain the point</param>
        /// <returns>True if anything was hit, false otherwise</returns>
        private bool GetFloorPos(out Vector3 pos)
        {
            pos = Vector3.zero;
            var position = Pointer.current.position.ReadValue();

            Ray ray = Camera.main.ScreenPointToRay(position);
            if (Physics.Raycast(ray, out RaycastHit hitinfo, 30, layerMask))
            {
                pos = hitinfo.point;
            
                return true;
            }
        
            Debug.Log("No hit");
            return false;
        }
    }
}
