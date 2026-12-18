using UnityEngine;

namespace LegendsOfHeroes.Arena
{
    /// <summary>
    /// Third-person practice movement. Assign a finished hero prefab; no primitive placeholder is generated.
    /// Mobile UI can drive MoveInput and LookInput through SetMoveInput / SetLookInput.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PracticeArenaController : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float moveSpeed = 5.5f;
        [SerializeField] private float rotationSpeed = 12f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private float lookSensitivity = 0.12f;
        private CharacterController motor;
        private Vector2 moveInput;
        private Vector2 lookInput;
        private float verticalSpeed;
        private float yaw;
        private float pitch = 18f;

        public void SetMoveInput(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1f);
        public void SetLookInput(Vector2 delta) => lookInput = delta;

        private void Awake()
        {
            motor = GetComponent<CharacterController>();
            if (cameraPivot == null)
            {
                Camera cam = Camera.main;
                if (cam != null) cameraPivot = cam.transform;
            }
        }

        private void Update()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            if (moveInput.sqrMagnitude < 0.001f)
                moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (Input.GetMouseButton(1))
                lookInput += new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 8f;
#endif
            yaw += lookInput.x * lookSensitivity;
            pitch = Mathf.Clamp(pitch - lookInput.y * lookSensitivity, 8f, 55f);
            lookInput = Vector2.zero;

            Vector3 forward = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
            Vector3 right = Quaternion.Euler(0, yaw, 0) * Vector3.right;
            Vector3 direction = forward * moveInput.y + right * moveInput.x;
            if (direction.sqrMagnitude > 1f) direction.Normalize();

            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
            }

            if (motor.isGrounded && verticalSpeed < 0) verticalSpeed = -2f;
            verticalSpeed += gravity * Time.deltaTime;
            Vector3 velocity = direction * moveSpeed;
            velocity.y = verticalSpeed;
            motor.Move(velocity * Time.deltaTime);

            if (cameraPivot != null)
            {
                cameraPivot.position = transform.position + Vector3.up * 1.55f;
                cameraPivot.rotation = Quaternion.Euler(pitch, yaw, 0);
                cameraPivot.position -= cameraPivot.forward * 5.5f;
            }
#if UNITY_EDITOR || UNITY_STANDALONE
            if (Input.GetKeyDown(KeyCode.Q)) UseSkill(0);
            if (Input.GetKeyDown(KeyCode.E)) UseSkill(1);
            if (Input.GetKeyDown(KeyCode.R)) UseSkill(2);
#endif
        }

        public void UseSkill(int slot)
        {
            if (slot < 0 || slot > 2) return;
            Debug.Log("Practice skill slot " + (slot + 1) + " requested. Connect the selected hero's ability prefab to activate its effect.");
        }

        public void ResetMoveInput() => moveInput = Vector2.zero;
    }
}