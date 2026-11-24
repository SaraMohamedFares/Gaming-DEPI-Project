
using UnityEngine;

namespace FirstPersonMobileTools.DynamicFirstPerson
{
    [RequireComponent(typeof(MovementController))]
    [RequireComponent(typeof(CameraLook))]
    public class nonMobileInput : MonoBehaviour
    {
        [HideInInspector]
        public float Sensitivity_X
        {
            private get { return _Sensitivity.x; }
            set { _Sensitivity.x = value * 50 / 3; }
        }

        [HideInInspector]
        public float Sensitivity_Y
        {
            private get { return _Sensitivity.y; }
            set { _Sensitivity.y = value * 50 / 3; }
        }

        [SerializeField] private bool LockCursor;
        [SerializeField] private Vector2 _Sensitivity = new Vector2(50f, 50f);

        private MovementController movementController;
        private CameraLook cameraLook;

        private void Start()
        {
            movementController = GetComponent<MovementController>();
            cameraLook = GetComponent<CameraLook>();

            if (Camera.main == null)
            {
                Debug.LogError(
                    "Can't find Main Camera! Set the camera tag to MainCamera.",
                    this
                );
            }
        }

        private void Update()
        {
#if UNITY_EDITOR
            // Mouse camera look
            if (cameraLook != null)
            {
                cameraLook.delta += new Vector2(
                    Input.GetAxis("Mouse X"),
                    Input.GetAxis("Mouse Y")
                ) * _Sensitivity;
            }

            // Keyboard movement
            Vector2 keyboardInput = new Vector2(
                Input.GetAxis("Horizontal"),
                Input.GetAxis("Vertical")
            );

            movementController.External_Input_Movement =
                keyboardInput.normalized;
#endif
        }

        private void OnValidate()
        {
            if (LockCursor)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }
}