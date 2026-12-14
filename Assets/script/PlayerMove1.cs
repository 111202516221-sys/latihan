using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerMove1 : MonoBehaviour
{
    [SerializeField] private CharacterController controller;
    [SerializeField] private Transform cameraTransform;

    [FormerlySerializedAs("movespeed")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float sprintSpeed = 10f;
    [FormerlySerializedAs("jumppower")]
        [SerializeField] private float jumpHeight = 2f;

        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private float groundedGravity = -2f;

    public Vector3 inputWASD { get; private set; }
        private Vector3 velocity;
        private bool isGrounded;

    private void Awake(){
        if (controller == null){
            controller = GetComponent<CharacterController>();
            }
        }

    private void Update(){
        Keyboard kb = Keyboard.current;
        if (controller == null) return;

        float inputX = kb == null
            ? 0f
            : (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
        float inputZ = kb == null
            ? 0f
            : (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
        inputWASD = new Vector3(inputX, 0f, inputZ);

        Vector3 moveDirection = Vector3.zero;
        if (cameraTransform != null){
            Vector3 cameraForward = cameraTransform.forward;
            Vector3 cameraRight = cameraTransform.right;
                cameraForward.y = 0f    ;
                cameraRight.y = 0f;

            if (cameraForward.sqrMagnitude > 0f){
                cameraForward.Normalize();
                }
            if (cameraRight.sqrMagnitude > 0f){
                cameraRight.Normalize();
                }

            moveDirection = cameraForward * inputZ + cameraRight * inputX;
            }
        if (moveDirection.sqrMagnitude > 1f){
            moveDirection.Normalize();
            }

        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0f){
            velocity.y = groundedGravity;
            }

        if (isGrounded && kb != null && kb.spaceKey.wasPressedThisFrame){
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

        velocity.y += gravity * Time.deltaTime;

        bool isSprinting = kb != null
            && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed);
        float currentSpeed = isSprinting ? sprintSpeed : moveSpeed;

        Vector3 motion = moveDirection * currentSpeed * Time.deltaTime;
            motion += Vector3.up * velocity.y * Time.deltaTime;
        controller.Move(motion);
    }
}

