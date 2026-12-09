using UnityEngine;
using UnityEngine.InputSystem;
using RPGTest.Architecture;
using RPGTest.Core;
using RPGTest.Core.Services;

namespace RPGTest.Overworld 
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float moveSpeed = 5f;

        [Header("Visual Ref")]
        public Animator animator;
        public SpriteRenderer spriteRenderer;

        private PlayerControls playerControls; 
        private Rigidbody rb;
        private Vector2 movementInput;
        private GameplayState gameplayState;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            playerControls = new PlayerControls();
            rb.constraints = RigidbodyConstraints.FreezeRotation; 
        }

        private void Start()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = true;
            }

            ServiceLocator.Current.TryGet(out gameplayState);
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
            rb.isKinematic = gameplayState != null && gameplayState.IsCutscenePlaying;

            if (IsInputBlocked())
            {
                movementInput = Vector2.zero;
                UpdateAnimationAndVisual();
                return; 
            }

            movementInput = playerControls.Gameplay.Move.ReadValue<Vector2>();
            UpdateAnimationAndVisual();
        }

        private void FixedUpdate()
        {
            if (rb.isKinematic) return;

            if (IsInputBlocked())
            {
                rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
                return;
            }

            Vector3 moveDirection = new Vector3(movementInput.x, 0f, movementInput.y);
            moveDirection.Normalize();

            rb.linearVelocity = new Vector3(moveDirection.x * moveSpeed, rb.linearVelocity.y, moveDirection.z * moveSpeed);
        }

        private void UpdateAnimationAndVisual()
        {
            bool isWalking = movementInput.magnitude > 0.1f;
            
            if (animator != null) 
            {
                animator.SetBool(AnimParams.IsWalking, isWalking);
            }
            
            if (movementInput.x > 0.1f) 
            {
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else if (movementInput.x < -0.1f) 
            {
                transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
        }

        private bool IsInputBlocked()
        {
            return gameplayState != null ? gameplayState.IsPlayerInputBlocked : GameplayState.IsDialogOpen;
        }
    }
}