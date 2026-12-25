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
    public class DmxDataScroll :
#if UDONSHARP
        UdonSharpBehaviour
#else
        MonoBehaviour
#endif
    {
        private readonly int _debugTexture = Shader.PropertyToID("_DebugTexture");
        private readonly int _dmxChannel = Shader.PropertyToID("_DMXChannel");

        public Image targetImage;
        public GameObject targetPanel;
        public bool isPanelActive;

        private MaterialPropertyBlock _props;

        public int currentChannel;
        public float currentChannelFloat;
        public float scrollSpeed = 10;

        public CustomRenderTexture[] debugTextures;
        public int currentDebugTextureIndex;

        [Header("Keybinds")] public KeyCode kPanelToggle = KeyCode.P;

        // TODO: optional use toggle instead
        [Space] public KeyCode kScrollHold = KeyCode.LeftControl;
        public KeyCode kScrollHoldAlt = KeyCode.LeftCommand;
        [Space] public KeyCode kTextureSelectHold = KeyCode.LeftShift;
        [Space] public KeyCode kTextureAdd = KeyCode.Plus;
        public KeyCode kTextureAddAlt = KeyCode.KeypadPlus;
        [Space] public KeyCode kTextureMinus = KeyCode.Minus;
        public KeyCode kTextureMinusAlt = KeyCode.KeypadMinus;

        private void Start()
        {
            SetPanelActive(isPanelActive);
        }

        private void SetPanelActive(bool isActive)
        {
            isPanelActive = isActive;
            targetPanel.SetActive(isActive);
        }

        private float _scrollInput;

        private void Update()
        {
            if (Input.GetKeyDown(kPanelToggle))
            {
                SetPanelActive(!isPanelActive);
            }

            if (!isPanelActive) return;

            if (Input.GetKey(kScrollHold) || Input.GetKey(kScrollHoldAlt))
            {
                _scrollInput = Input.GetAxisRaw("Mouse ScrollWheel");

                if (_scrollInput != 0)
                {
                    currentChannelFloat =
                        Mathf.Clamp(currentChannelFloat - _scrollInput * scrollSpeed, 0, ushort.MaxValue);
                    currentChannel = Mathf.FloorToInt(currentChannelFloat);
                    targetImage.material.SetInteger(_dmxChannel, currentChannel);
                }
            }
            else
            {
                _scrollInput = 0;
            }

            // TODO: with left shift scale panel Y;

            // texture choose
            if (Input.GetKey(kTextureSelectHold))
            {
                if (Input.GetKeyDown(kTextureAdd) || Input.GetKeyDown(kTextureAddAlt))
                {
                    currentDebugTextureIndex = Mathf.Clamp(currentDebugTextureIndex + 1, 0, debugTextures.Length - 1);
                    SetTargetDebugTexture();
                }

                if (Input.GetKeyDown(kTextureMinus) || Input.GetKeyDown(kTextureMinusAlt))
                {
                    currentDebugTextureIndex = Mathf.Clamp(currentDebugTextureIndex - 1, 0, debugTextures.Length - 1);
                    SetTargetDebugTexture();
                }
            }
        }

        private void SetTargetDebugTexture()
        {
            targetImage.material.SetTexture(_debugTexture, debugTextures[currentDebugTextureIndex]);
        }
    }
}