
using UnityEngine;

namespace FirstPersonMobileTools.Utility
{
    public class FovKick : MonoBehaviour
    {
        [HideInInspector] public float m_OriginalFov = 0f;

        private Camera m_Camera;

        private void Start()
        {
            m_Camera = GetComponentInChildren<Camera>();

            if (m_Camera != null)
            {
                m_OriginalFov = m_Camera.fieldOfView;
            }
        }
    }
}
