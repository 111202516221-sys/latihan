using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class main_camera : MonoBehaviour
{
    public Transform target;
        [SerializeField] private float distance = 5f;
        [SerializeField] private float sensitivity = 0.2f;
        [SerializeField] private float focusHeight = 1.5f;
        [SerializeField] private float minPitch = -30f;
        [SerializeField] private float maxPitch = 70f;
        [SerializeField] private float yaw;

    [FormerlySerializedAs("picth")]
        [SerializeField] private float pitch = 15f;

    [FormerlySerializedAs("collisionmask")]
        [SerializeField] private LayerMask collisionMask;
        [SerializeField] private float collisionRadius = 0.2f;
        [SerializeField] private float cameraPadding = 0.1f;

    private void Start(){
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update(){
        Keyboard kb = Keyboard.current;
            bool altHold = kb != null && (kb.leftAltKey.isPressed || kb.rightAltKey.isPressed);
                Cursor.lockState = altHold ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = altHold;

            if (altHold || Mouse.current == null) return;

        Vector2 mouseInput = Mouse.current.delta.ReadValue();
            yaw += mouseInput.x * sensitivity;
            pitch -= mouseInput.y * sensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    private void LateUpdate(){
        if (target == null) return;

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focusPoint = target.position + Vector3.up * focusHeight;
            Vector3 direction = rotation * Vector3.back;
            Vector3 desiredPosition = focusPoint + direction * distance;
            Vector3 finalPosition = desiredPosition;

        if (Physics.SphereCast( focusPoint, collisionRadius, direction,
                                out RaycastHit hit, distance, collisionMask,
                                QueryTriggerInteraction.Ignore)){
            finalPosition = focusPoint + direction * Mathf.Max(0f, hit.distance - cameraPadding);
        }

        transform.position = finalPosition;
        transform.LookAt(focusPoint);
    }
}
