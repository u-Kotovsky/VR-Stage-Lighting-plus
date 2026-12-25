#if UDONSHARP
using UdonSharp;
#endif
using UnityEngine;
using UnityEngine.UI;

namespace VRSL
{
#if UDONSHARP
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
#endif
    public class DmxTextureToggle :
#if UDONSHARP
        UdonSharpBehaviour
#else
        MonoBehaviour
#endif
    {
        private readonly int _selectTexture = Shader.PropertyToID("_SelectTexture");
        public Image targetImage;

        public GameObject targetPanel;
        public bool isPanelActive;
        
        [Header("Keybinds")]
        
        public KeyCode kPanelToggle = KeyCode.K;
        public KeyCode kTexture0 = KeyCode.Alpha1;
        public KeyCode kTexture1 = KeyCode.Alpha2;

        private void Start()
        {
            SetPanelActive(isPanelActive);
        }

        private void SetPanelActive(bool isActive)
        {
            isPanelActive = isActive;
            targetPanel.SetActive(isActive);
        }

        private void Update()
        {
            if (Input.GetKeyDown(kPanelToggle))
            {
                SetPanelActive(!isPanelActive);
            }

            if (!isPanelActive) return;

            if (Input.GetKeyDown(kTexture0))
            {
                targetImage.material.SetInteger(_selectTexture, 0);
            }

            if (Input.GetKeyDown(kTexture1))
            {
                targetImage.material.SetInteger(_selectTexture, 1);
            }
        }
    }
}