using UnityEngine;

using RPGTest.Architecture;
using RPGTest.Core.Services;
using RPGTest.Interfaces;

namespace RPGTest.Overworld  
{
    public class PlayerInteraction : MonoBehaviour
    {
        [Header("Interaction Settings")]
        public float interactionRadius = 1.5f;
        public LayerMask interactableLayer;

        private PlayerControls playerControls;
        private IInteractable currentTarget;

        private void Awake()
        {
            playerControls = new PlayerControls();
            playerControls.Gameplay.Interact.performed += _ => TryInteract();
        }

        private void OnEnable() 
        { 
            playerControls.Gameplay.Enable();
        }

        private void OnDisable() 
        {
             playerControls.Gameplay.Disable();
        }

        private void Update()
        {
            if (IsInputBlocked())
            {
                ClearTarget();
                return;
            }

            IInteractable closest = FindClosestInteractable();

            if (closest != currentTarget)
            {
                ClearTarget();
                currentTarget = closest;
                currentTarget?.ShowInteractIcon();
            }
        }

        private IInteractable FindClosestInteractable()
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, interactionRadius, interactableLayer);
            IInteractable closest = null;
            float minDistance = float.MaxValue;

            foreach (Collider col in colliders)
            {
                IInteractable interactable = col.GetComponent<IInteractable>();
                if (interactable == null) continue;

                float distance = Vector3.Distance(transform.position, col.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closest = interactable;
                }
            }

            return closest;
        }

        private static bool IsInputBlocked()
        {
            return ServiceLocator.Current.TryGet(out GameplayState state)
                ? state.IsPlayerInputBlocked
                : GameplayState.IsDialogOpen;
        }

        private void ClearTarget()
        {
            if (currentTarget != null)
            {
                currentTarget.HideInteractIcon();
                currentTarget = null;
            }
        }

        private void TryInteract()
        {
            if (IsInputBlocked()) return;
            currentTarget?.Interact();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionRadius);
        }
    }
}