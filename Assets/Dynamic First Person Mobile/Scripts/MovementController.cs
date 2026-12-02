using UnityEngine;
using FirstPersonMobileTools.Utility;

namespace FirstPersonMobileTools.DynamicFirstPerson
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(CameraLook))]
    public class MovementController : MonoBehaviour
    {
        [Header("Joystick")]
        [SerializeField] private Joystick m_Joystick;

        [Header("Movement Settings")]
        [SerializeField] private float m_WalkSpeed = 2.0f;
        [SerializeField] private float m_Acceleration = 5.0f;

        [Header("Gravity")]
        [SerializeField] private float m_Gravity = 10.0f;

        private CharacterController m_CharacterController;
        private CameraLook m_CameraLook;

        private Vector3 m_MovementDirection;

        private const float m_StickToGround = -1f;

        public Vector2 External_Input_Movement;

        private void Start()
        {
            m_CharacterController = GetComponent<CharacterController>();
            m_CameraLook = GetComponent<CameraLook>();
        }

        private Vector2 Input_Movement
        {
            get
            {
                if (m_Joystick != null)
                {
                    return new Vector2(
                        m_Joystick.Horizontal,
                        m_Joystick.Vertical
                    );
                }

                return Vector2.zero;
            }
        }

        private void Update()
        {
            HandleMovement();
            HandleGravity();

            m_CharacterController.Move(
                m_MovementDirection * Time.deltaTime
            );
        }

        private void HandleMovement()
        {
            Vector2 input = Input_Movement;

#if UNITY_EDITOR
            input += External_Input_Movement;
#endif

            input = Vector2.ClampMagnitude(input, 1f);

            Vector3 targetDirection =
                input.y * transform.forward * m_WalkSpeed +
                input.x * transform.right * m_WalkSpeed;

            m_MovementDirection.x = Mathf.Lerp(
                m_MovementDirection.x,
                targetDirection.x,
                m_Acceleration * Time.deltaTime
            );

            m_MovementDirection.z = Mathf.Lerp(
                m_MovementDirection.z,
                targetDirection.z,
                m_Acceleration * Time.deltaTime
            );
        }

        private void HandleGravity()
        {
            if (m_CharacterController.isGrounded)
            {
                m_MovementDirection.y = m_StickToGround;
            }
            else
            {
                m_MovementDirection.y -= m_Gravity * Time.deltaTime;
            }
        }
        public void ResetMovement()
        {
            m_MovementDirection = Vector3.zero;
        }
    }
}