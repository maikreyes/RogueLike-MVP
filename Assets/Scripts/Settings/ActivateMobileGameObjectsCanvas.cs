using UnityEngine;

namespace Game.Core.Settings
{
    public class ActivateMobileGameObjectsCanvas : MonoBehaviour
    {
        [SerializeField]
        private GameObject m_mobileCanvas;

        void Awake()
        {
            m_mobileCanvas.SetActive(Application.isMobilePlatform);
        }
    }
}
