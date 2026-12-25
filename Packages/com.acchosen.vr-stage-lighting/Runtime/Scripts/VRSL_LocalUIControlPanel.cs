using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
#if UDONSHARP
using UdonSharp;
using VRC.SDKBase;
using static VRC.SDKBase.VRCShader;
#else
using static UnityEngine.Shader;
using UnityEngine.Rendering;
#endif

#if UNITY_EDITOR && !COMPILER_UDONSHARP
using UnityEditor;
using System.Collections.Generic;
#endif

using TMPro;

namespace VRSL
{    
    public enum VolumetricQualityModes
    {
        High,
        Medium,
        Low
    }
    
    public enum DefaultQualityModes
    {
        High,
        Low
    }

#if UDONSHARP
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
#endif
    public class VRSL_LocalUIControlPanel : 
#if UDONSHARP
        UdonSharpBehaviour
#else
        MonoBehaviour
#endif
    {
        #region Constants and readonly values
        public const int MaxUniverseCount = 30;
        private readonly int _universalIntensity = Shader.PropertyToID("_UniversalIntensity");
        private readonly int _mainTex = Shader.PropertyToID("_MainTex");
        private readonly int _disableStrobe = Shader.PropertyToID("_DisableStrobe");
        private readonly int _maximumSmoothnessDmx = Shader.PropertyToID("_MaximumSmoothnessDMX");
        private readonly int _minimumSmoothnessDmx = Shader.PropertyToID("_MinimumSmoothnessDMX");
        private readonly int _samplingTexture = Shader.PropertyToID("_SamplingTexture");
        private readonly int _parameterMap = Shader.PropertyToID("_ParameterMap");
        #endregion
        
        #region DMX-required references
        public Texture videoSampleTargetTexture;
        public Texture dmxParametersMap;
        public Material dmxParametersMaterial;
        public Material targetDeserializerMaterial;
        public CustomRenderTexture globalChannelCrt;
        #endregion

        #region Fixtures
        [SerializeField, HideInInspector]
        private VRStageLighting_AudioLink_Laser[] audioLinkLasers;
        [SerializeField, HideInInspector]
        private VRStageLighting_AudioLink_Static[] audiolinkLights;
        [SerializeField, HideInInspector]
        private VRStageLighting_DMX_Static[] dmxLights;
        #endregion
        
        #region Quality modes
        [Header("Quality Modes")]
        public VolumetricQualityModes volumetricQuality;
        public bool lockVolumetricQualityMode;
        [Space(5.0f)]
        public DefaultQualityModes blinderProjectionQuality;
        public bool lockBlinderProjectionQualityMode;
        [Space(5.0f)]
        public DefaultQualityModes parProjectionQuality;
        public bool lockParProjectionQualityMode;
        [Space(5.0f)]
        public DefaultQualityModes otherProjectionQuality;
        public bool lockOtherProjectionQualityMode;
        [Space(5.0f)]
        public DefaultQualityModes discoballQuality;
        public bool lockDiscoballQualityMode;
        [Space(5.0f)]
        public DefaultQualityModes lensFlareQuality;
        public bool lockLensFlareQualityMode;
        [Space(5.0f)]
        public DefaultQualityModes strobeQuality;
        #endregion
        
        #region Materials
        [Header("Materials")]
        public Material[] fixtureMaterials;
        public Material[] volumetricMaterials;
        public Material[] projectionMaterials;
        public Material[] discoBallMaterials;
        public Material[] laserMaterials;
        #endregion
        
        [Space(5)]
        [Header("Post Processing Animators")]
        public Animator bloomAnimator;
        
        #region UI elements
        [Space(5)]
        [Header("UI Sliders")]
        public Slider masterSlider;
        public Slider fixtureSlider;
        public Slider volumetricSlider;
        public Slider projectionSlider;
        public Slider discoBallSlider;
        public Slider laserSlider;
        public Slider bloomSlider;
        public Text masterSliderText, fixtureSliderText, volumetricSliderText, projectionSliderText, discoBallSliderText, laserSliderText, bloomSliderText;

        public TextMeshProUGUI masterSliderTextPro, fixtureSliderTextPro, volumetricSliderTextPro, projectionSliderTextPro, discoBallSliderTextPro, laserSliderTextPro, bloomSliderTextPro;

        public TextMeshProUGUI versionTextPro;
        
        public float fixtureIntensityMax = 1.0f, volumetricIntensityMax = 1.0f, projectionIntensityMax = 1.0f, discoballIntensityMax = 1.0f, laserIntensityMax = 1.0f;
        
        public Button strobeHighButton, strobeLowButton;
        
        public Toggle volumetricNoiseToggle;
        public Button volumetricHighButton,volumetricMedButton, volumetricLowButton;
        public Text volumetricHighText, volumetricMedText, volumetricLowText;
        public Button blinderProjectionHighButton,  blinderProjectionLowButton;
        public Text blinderProjectionHighText,  blinderProjectionLowText;
        
        public Button parProjectionHighButton,  parProjectionLowButton;
        public Text parProjectionHighText,  parProjectionLowText;
        public Button otherProjectionHighButton,  otherProjectionLowButton;
        public Text otherProjectionHighText,  otherProjectionLowText;
        
        public Button discoballHighButton,  discoballLowButton;
        public Text discoballHighText,  discoballLowText;
        public Button lensFlareHighButton,  lensFlareLowButton;
        public Text lensFlareHighText, lensFlareLowText;

        public Button globalStrobeToggleButton;
        public Text globalStrobeLabel;
        #endregion
        
        public bool isUsingDMX = true;
        public bool isUsingAudioLink = true;

        #region DMX Modes
        [Space(10)]
        [Header("0 = Horizontal Mode  1 = Vertical Mode  2 = Legacy Mode")]
        [Range(0 ,2)]
        public int DMXMode;
        
        private const int HORIZONTAL_MODE = 0;
        private const int VERTICAL_MODE = 1;
        private const int LEGACY_MODE = 2;
        #endregion

        #region GI
        [Space(20)]
        public bool delayStrobeForGI = true;
        [HideInInspector]
        public bool useDMXGI;
        #endregion
        
        #region CRTs
        [Space(5)]
        public CustomRenderTexture[] DMX_CRTS_Horizontal,
            DMX_CRTS_Vertical,
            DMX_CRTS_Legacy,
            AudioLink_CRTs;
        private int 
            _Udon_DMXGridRenderTexture, 
            _Udon_DMXGridRenderTextureMovement, 
            _Udon_DMXGridSpinTimer, 
            _Udon_DMXGridStrobeTimer, 
            _Udon_DMXGridStrobeOutput;
        #endregion

        [HideInInspector]
        public int fixtureGizmos;

        [HideInInspector]
        public float 
            panRangeTarget = 180f, 
            tiltRangeTarget = -180f;

        [HideInInspector]
        public bool useLegacyStaticLights;

        #region InGame interpolation
        //public bool adjustInGameInterpolation;
        public bool separateInGameInterpolationSpeed = true;
        public float inGameInterpolationModifier = 1.55f;
        #endregion
        
        public bool outputDebugLogs;

        [HideInInspector]
        public int volumetricMeshQuality;

        [HideInInspector, Obsolete("Being replaced by FixtureManager")]
        public string fixtureDefGUID = "4d88361aa1276d64d8a60009bfb590ed";

        [HideInInspector]
        public string fixtureSaveFile = "NONE";

        #region Properties
        [SerializeField, FieldChangeCallback(nameof(VolumetricNoise))]
        private bool _volumetricNoise = true;
        public bool VolumetricNoise
        {
#if (UNITY_ANDROID || UNITY_IOS) && UDONSHARP
            set {
                _volumetricNoise = false;
                _CheckDepthLightStatus();
            }
            get => false;
#else
            set
            {
                _volumetricNoise = value;
                _CheckDepthLightStatus();
            }
            get => _volumetricNoise;
#endif
        }

        [SerializeField, FieldChangeCallback(nameof(RequireDepthLight))]
        private bool _requireDepthLight = true;
        public bool RequireDepthLight
        {
#if (UNITY_ANDROID || UNITY_IOS) && UDONSHARP
            set {
                _requireDepthLight = false;
                _CheckDepthLightStatus();
                _DepthLightStatusReport();
            }
            get => false;
#else
            set
            {
                _requireDepthLight = value;
                _CheckDepthLightStatus();
            }
            get => _requireDepthLight;
#endif
        }

        [SerializeField, FieldChangeCallback(nameof(GlobalDisableStrobe))]
        private bool _globalDisableStrobe = false;
        public bool GlobalDisableStrobe
        {
            set
            {
                _globalDisableStrobe = value;
                SetStrobeTextureStatus();
                Debug.Log($"{GetPrefix(nameof(GlobalDisableStrobe))} disable strobe?: {GlobalDisableStrobe}");
            }
            get => _globalDisableStrobe;
        }
        #endregion

        public float _targetCRTUpdateRate;

        public void _ToggleGlobalStrobe()
        {
            GlobalDisableStrobe = !GlobalDisableStrobe;
            Debug.Log($"{GetPrefix(nameof(_ToggleGlobalStrobe))} toggle disable strobe?: {GlobalDisableStrobe}");
        }

        public readonly string Prefix = nameof(VRSL_LocalUIControlPanel);

        private string GetPrefix(string methodName) =>
            $"[{Prefix}:{methodName}]";

        private void SetStrobeTextureStatus()
        {
            foreach(var renderTexture in DMX_CRTS_Legacy)
            {
                SetCrtStrobe(renderTexture);
            }
            foreach(var renderTexture in DMX_CRTS_Horizontal)
            {
                SetCrtStrobe(renderTexture);
            }
            foreach(var renderTexture in DMX_CRTS_Vertical)
            {
                SetCrtStrobe(renderTexture);
            }
            SetGlobalStrobeUI();     
        }

        private void SetCrtStrobe(CustomRenderTexture renderTexture)
        {
            if (renderTexture == null) return;
            if (renderTexture.name.Contains("Strobe") && renderTexture.material.HasProperty(_disableStrobe))
            {
                renderTexture.material.SetFloat(_disableStrobe, GlobalDisableStrobe ? 1f : 0f);
            }
            Debug.Log($"{GetPrefix(nameof(SetCrtStrobe))} Disable strobe?: {GlobalDisableStrobe}");
        }
        
        private void _SetTextureIDS()
        {
            _Udon_DMXGridRenderTexture = PropertyToID("_Udon_DMXGridRenderTexture");
            _Udon_DMXGridRenderTextureMovement = PropertyToID("_Udon_DMXGridRenderTextureMovement");
            _Udon_DMXGridSpinTimer = PropertyToID("_Udon_DMXGridSpinTimer");
            _Udon_DMXGridStrobeTimer = PropertyToID("_Udon_DMXGridStrobeTimer");
            _Udon_DMXGridStrobeOutput = PropertyToID("_Udon_DMXGridStrobeOutput");
        }

        private void ReduceInGameInterpolation()
        {
            if (!separateInGameInterpolationSpeed) return;
            
            foreach(var renderTexture in DMX_CRTS_Horizontal)
            {
                if (renderTexture.material != null && renderTexture.material.name.Contains("Interpolated"))
                {
                    float max = Mathf.Clamp01(renderTexture.material.GetFloat(_maximumSmoothnessDmx));
                    float min = Mathf.Clamp01(renderTexture.material.GetFloat(_minimumSmoothnessDmx));
                    renderTexture.material.SetFloat(_maximumSmoothnessDmx, Mathf.Clamp01(max/inGameInterpolationModifier));
                    renderTexture.material.SetFloat(_minimumSmoothnessDmx, Mathf.Clamp01(min/inGameInterpolationModifier));
                }
            }
            foreach(var renderTexture in DMX_CRTS_Vertical)
            {
                if (renderTexture.material != null && renderTexture.material.name.Contains("Interpolated"))
                {
                    float max = Mathf.Clamp01(renderTexture.material.GetFloat(_maximumSmoothnessDmx));
                    float min = Mathf.Clamp01(renderTexture.material.GetFloat(_minimumSmoothnessDmx));
                    renderTexture.material.SetFloat(_maximumSmoothnessDmx, Mathf.Clamp01(max/inGameInterpolationModifier));
                    renderTexture.material.SetFloat(_minimumSmoothnessDmx, Mathf.Clamp01(min/inGameInterpolationModifier));
                }
            }
            foreach(var renderTexture in DMX_CRTS_Legacy)
            {
                if (renderTexture.material != null && renderTexture.material.name.Contains("Interpolated"))
                {
                    float max = Mathf.Clamp01(renderTexture.material.GetFloat(_maximumSmoothnessDmx));
                    float min = Mathf.Clamp01(renderTexture.material.GetFloat(_minimumSmoothnessDmx));
                    renderTexture.material.SetFloat(_maximumSmoothnessDmx, Mathf.Clamp01(max/inGameInterpolationModifier));
                    renderTexture.material.SetFloat(_minimumSmoothnessDmx, Mathf.Clamp01(min/inGameInterpolationModifier));
                }
            }
        }

        public void OnEnable() 
        {
            _CheckDepthLightStatus();
        }
        
        private void Start()
        {
            _ApplyDmxParameterMap();
            _EnsureDeserializerGotVideoCRT();
            _CheckBloomAnimator();
            _SetTextureIDS();
            _CheckDepthLightStatus();
            _SetFinalIntensity();
            _SetFixtureIntensity();
            _SetVolumetricIntensity();
            _SetProjectionIntensity();
            _SetDiscoBallIntensity();
            _SetBloomIntensity();
            _CheckDMX();
            _CheckAudioLink();
            _ForceUpdateVideoSampleTexture();
            _SetVolumetricQualityMode();
            _SetBlinderProjectionQualityMode();
            _SetParProjectionQualityMode();
            _SetOtherProjectionQualityMode();
            _SetDiscoBallQualityMode();
            _SetLensFlareQualtiyMode();
            _CheckButtonLockStatus();
            _SetStrobeHigh();

#if !UNITY_EDITOR
            ReduceInGameInterpolation();
#endif
            SetStrobeTextureStatus();
        }

        private void OnApplicationQuit()
        {
            _ForceClearVideoSampleTextures();
        }

        /// <summary>
        /// Apply SourceVideoTexture on targetDeserializerMaterial and globalChannelCrt.
        /// </summary>
        private void _EnsureDeserializerGotVideoCRT()
        {
            if (!targetDeserializerMaterial)
            {
                Debug.LogError($"{GetPrefix(nameof(_EnsureDeserializerGotVideoCRT))} Deserializer material on '{gameObject.name}' was not found. Please assign one.");
                return;
            }

            if (!videoSampleTargetTexture)
            {
                Debug.LogError($"{GetPrefix(nameof(_EnsureDeserializerGotVideoCRT))} VideoCRT on '{gameObject.name}' was not found. Please assign one.");
                return;
            }

            if (!targetDeserializerMaterial.HasTexture(_mainTex))
            {
                Debug.LogError($"{GetPrefix(nameof(_EnsureDeserializerGotVideoCRT))} Deserializer material on '{gameObject.name}' doesn't have texture property.");
                return;
            }
            
            targetDeserializerMaterial.SetTexture(_mainTex, videoSampleTargetTexture);

            if (!globalChannelCrt)
            {
                Debug.LogError($"{GetPrefix(nameof(_EnsureDeserializerGotVideoCRT))} Global channel container was not found (GlobalChannelCRT) on '{gameObject.name}' please assign one.");
                return;
            }

            globalChannelCrt.material = targetDeserializerMaterial;
        }

        /// <summary>
        /// Apply DMX Parameter Texture Map to the DMX Parameter Material
        /// </summary>
        private void _ApplyDmxParameterMap()
        {
            if (!dmxParametersMaterial)
            {
                Debug.LogError($"{GetPrefix(nameof(_ApplyDmxParameterMap))} DMX Parameters material is invalid.");
                return;
            }

            if (!dmxParametersMap)
            {
                Debug.LogError($"{GetPrefix(nameof(_ApplyDmxParameterMap))} DMX Parameters texture is invalid.");
                return;
            }

            ApplyIfPropertyExists(dmxParametersMaterial, _parameterMap, dmxParametersMap);
        }
        
        private void _CheckBloomAnimator()
        {
            if (bloomAnimator) return;
            var anim = GameObject.Find("PostProcessingExample-Bloom");
            if (anim) bloomAnimator = anim.GetComponent<Animator>();
        }
        
        private void _CheckButtonLockStatus()
        {
            if (lockVolumetricQualityMode)
            {
                SetButtonInteractableSafe(volumetricHighButton, false);
                SetButtonInteractableSafe(volumetricMedButton, false);
                SetButtonInteractableSafe(volumetricLowButton, false);
            }
            if (lockBlinderProjectionQualityMode)
            {
                SetButtonInteractableSafe(blinderProjectionHighButton, false);
                SetButtonInteractableSafe(blinderProjectionLowButton, false);
            }
            if (lockLensFlareQualityMode)
            {
                SetButtonInteractableSafe(lensFlareHighButton, false);
                SetButtonInteractableSafe(lensFlareLowButton, false);
            }
            if (lockParProjectionQualityMode)
            {
                SetButtonInteractableSafe(parProjectionHighButton, false);
                SetButtonInteractableSafe(parProjectionLowButton, false);
            }
            if (lockOtherProjectionQualityMode)
            {
                SetButtonInteractableSafe(otherProjectionHighButton, false);
                SetButtonInteractableSafe(otherProjectionLowButton, false);
            }
            if (lockDiscoballQualityMode)
            {
                SetButtonInteractableSafe(discoballHighButton, false);
                SetButtonInteractableSafe(discoballLowButton, false);
            }
        }
        
        #region UI Util
        private void SetGlobalStrobeUI()
        {
            globalStrobeToggleButton.gameObject.SetActive(isUsingDMX);
            UpdateStrobeButtons();
        }
        
        private void SetTextSafe(Text text, string value)
        {
            if (text)
            {
                text.text = value;
            }
        }

        private void SetTextSafe(TextMeshProUGUI text, string value)
        {
            if (text)
            {
                text.text = value;
            }
        }
        
        private void SetButtonInteractableSafe(Button button, bool interactable)
        {
            if (button)
            {
                button.interactable = interactable;
            }
        }

        private void SetButtonInteractableSafe(Button buttonHigh, Button buttonMedium, Button buttonLow, VolumetricQualityModes quality)
        {
            SetButtonInteractableSafe(buttonHigh, quality != VolumetricQualityModes.High);
            SetButtonInteractableSafe(buttonMedium, quality != VolumetricQualityModes.Medium);
            SetButtonInteractableSafe(buttonLow, quality != VolumetricQualityModes.Low);
        }

        private void SetButtonInteractableSafe(Button buttonHigh, Button buttonLow, DefaultQualityModes quality)
        {
            SetButtonInteractableSafe(buttonHigh, quality != DefaultQualityModes.High);
            SetButtonInteractableSafe(buttonLow, quality != DefaultQualityModes.Low);
        }
        #endregion

        #region Quality buttons
        #region Volumetric Quality Buttons
        public void UpdateVolumetricButtons() // Safe update UI buttons
        {
            SetButtonInteractableSafe(volumetricHighButton, volumetricMedButton, volumetricLowButton, volumetricQuality);
        }
        
        public void _SetVolumetricHigh()
        {
            if (lockVolumetricQualityMode) return;
            volumetricQuality = VolumetricQualityModes.High;
            _SetVolumetricQualityMode();
            UpdateVolumetricButtons();
        }
        
        public void _SetVolumetricMed()
        {
            if (lockVolumetricQualityMode) return;
            volumetricQuality = VolumetricQualityModes.Medium;
            _SetVolumetricQualityMode();
            UpdateVolumetricButtons();
        }
        
        public void _SetVolumetricLow()
        {
            if (lockVolumetricQualityMode) return;
            volumetricQuality = VolumetricQualityModes.Low;
            _SetVolumetricQualityMode();
            UpdateVolumetricButtons();
        }
        #endregion
        #region Projection Blinders Quality Buttons
        public void UpdateBlindersButtons() // Safe update UI buttons
        {
            SetButtonInteractableSafe(blinderProjectionHighButton, blinderProjectionLowButton, blinderProjectionQuality);
        }
        
        public void _SetProjectionBlindersHigh()
        {
            if (lockBlinderProjectionQualityMode) return;
            blinderProjectionQuality = DefaultQualityModes.High;
            _SetBlinderProjectionQualityMode();
            UpdateBlindersButtons();
        }
        public void _SetProjectionBlindersLow()
        {
            if (lockBlinderProjectionQualityMode) return;
            blinderProjectionQuality = DefaultQualityModes.Low;
            _SetBlinderProjectionQualityMode();
            UpdateBlindersButtons();
        }
        #endregion
        #region Projection Pars Quality Buttons
        public void UpdateParsButtons() // Safe update UI buttons
        {
            SetButtonInteractableSafe(parProjectionHighButton, parProjectionLowButton, parProjectionQuality);
        }
        public void _SetProjectionParsHigh()
        {
            if (lockParProjectionQualityMode) return;
            parProjectionQuality = DefaultQualityModes.High;
            _SetParProjectionQualityMode();
            UpdateParsButtons();
        }
        public void _SetProjectionParsLow()
        {
            if (lockParProjectionQualityMode) return;
            parProjectionQuality = DefaultQualityModes.Low;
            _SetParProjectionQualityMode();
            UpdateParsButtons();
        }
        #endregion
        #region Projection Other Quality Buttons
        public void UpdateOtherButtons() // Safe update UI buttons
        {
            SetButtonInteractableSafe(otherProjectionHighButton, otherProjectionLowButton, otherProjectionQuality);
        }
        public void _SetProjectionOtherHigh()
        {
            if (lockOtherProjectionQualityMode) return;
            otherProjectionQuality = DefaultQualityModes.High;
            _SetOtherProjectionQualityMode();
            UpdateOtherButtons();
        }
        public void _SetProjectionOtherLow()
        {
            if (lockOtherProjectionQualityMode) return;
            otherProjectionQuality = DefaultQualityModes.Low;
            _SetOtherProjectionQualityMode();
            UpdateOtherButtons();
        }
        #endregion
        #region Discoball Quality Buttons
        public void UpdateDiscoButtons() // Safe update UI buttons
        {   
            SetButtonInteractableSafe(discoballHighButton, discoballLowButton, discoballQuality);
        }
        public void _SetDiscoballHigh()
        {
            if (lockDiscoballQualityMode) return;
            discoballQuality = DefaultQualityModes.High;
            _SetDiscoBallQualityMode();
            UpdateDiscoButtons();
        }
        public void _SetDiscoballLow()
        {
            if (lockDiscoballQualityMode) return;
            discoballQuality = DefaultQualityModes.Low;
            _SetDiscoBallQualityMode();
            UpdateDiscoButtons();
        }
        #endregion
        #region Lens Flare Quality Buttons
        public void UpdateLensFlareButtons() // Safe update UI buttons
        {   
            SetButtonInteractableSafe(lensFlareHighButton, lensFlareLowButton, lensFlareQuality);
        }

        public void _SetLensFlareHigh()
        {
            if (lockLensFlareQualityMode) return;
            lensFlareQuality = DefaultQualityModes.High;
            _SetLensFlareQualtiyMode();
            UpdateLensFlareButtons();
        }

        public void _SetLensFlareLow()
        {
            if (lockLensFlareQualityMode) return;
            lensFlareQuality = DefaultQualityModes.Low;
            _SetLensFlareQualtiyMode();
            UpdateLensFlareButtons();
        }
        #endregion
        #region Strobe Quality Buttons
        public void UpdateStrobeButtons() // Safe update UI buttons
        {
            SetButtonInteractableSafe(strobeHighButton, strobeLowButton, strobeQuality);
        }

        public void _SetStrobeHigh()
        {
            //if (lockLensFlareQualityMode) return;
            strobeQuality = DefaultQualityModes.High;
            _SetStrobeQualtiyMode();
            UpdateStrobeButtons();
        }

        public void _SetStrobeLow()
        {
            //if (lockLensFlareQualityMode) return;
            strobeQuality = DefaultQualityModes.Low;
            _SetStrobeQualtiyMode();
            UpdateStrobeButtons();
        }
        #endregion
        #endregion

        public void _UpdateAllQualityModes()
        {
            _SetDiscoBallQualityMode();
            _SetVolumetricQualityMode();
            _SetParProjectionQualityMode();
            _SetOtherProjectionQualityMode();
            _SetBlinderProjectionQualityMode();
            _SetLensFlareQualtiyMode();
        }
        
        #region Set Quality Mode Methods
        public void _SetVolumetricQualityMode()
        {
            SetVolumetricQuality();
        }

        public void _SetBlinderProjectionQualityMode()
        {
            SetBlinderProjectionQuality();
        }

        public void _SetParProjectionQualityMode()
        {
            SetParProjectionQuality();
        }

        public void _SetOtherProjectionQualityMode()
        {
            SetOtherProjectionQuality();
        }
        public void _SetDiscoBallQualityMode()
        {
            SetDiscoballQuality();
        }

        public void _SetLensFlareQualtiyMode()
        {
            SetLensFlareQuality();
        }
        public void _SetStrobeQualtiyMode()
        {
            SetStrobeQuality();
        }
        
        private void SetStrobeQuality()
        {
            GlobalDisableStrobe = strobeQuality == DefaultQualityModes.Low;
        }
        #endregion

        public void _CheckDepthLightStatus()
        {
            foreach(var material in volumetricMaterials)
            {
                material.SetInt("_PotatoMode", VolumetricNoise ? 0 : 1);
                material.SetInt("_UseDepthLight", RequireDepthLight ? 1 : 0);
                ApplyKeywordIfPropertyExists(material, PropertyToID("_UseDepthLight"), "_USE_DEPTH_LIGHT");
                ApplyKeywordIfPropertyExists(material, PropertyToID("_MAGIC_NOISE_ON_MED"), "_MAGIC_NOISE_ON_MED");
                ApplyKeywordIfPropertyExists(material, PropertyToID("_MAGIC_NOISE_ON_HIGH"), "_MAGIC_NOISE_ON_HIGH");
                ApplyKeywordIfPropertyExists(material, PropertyToID("_PotatoMode"), "_POTATO_MODE_ON");
            }
            
            foreach(var material in projectionMaterials)
            {
                material.SetInt("_UseDepthLight", RequireDepthLight ? 1 : 0);
            }
            
            foreach(var material in fixtureMaterials)
            {
                material.SetInt("_UseDepthLight", RequireDepthLight ? 1 : 0);
                /*if (material.HasProperty("_UseDepthLight"))
                {
                    SetKeyword(material, "_USE_DEPTH_LIGHT", Mathf.FloorToInt(material.GetInt("_UseDepthLight")) == 1);
                }*/
                // Why there Mathf.FloorToInt??? We are reading integer either way. WTF!
                //ApplyKeywordIfPropertyExists(material, PropertyToID("_UseDepthLight"), "_USE_DEPTH_LIGHT", material.GetInt("_UseDepthLight"));
                ApplyKeywordIfPropertyExists(material, PropertyToID("_UseDepthLight"), "_USE_DEPTH_LIGHT");
            }
        }
        
        #region CustomRenderTexture methods
        private void EnableCrts(CustomRenderTexture[] customRenderTextures)
        {
            foreach(var customRenderTexture in customRenderTextures)
            {
                customRenderTexture.updateMode = CustomRenderTextureUpdateMode.Realtime;
#if UNITY_2022
                customRenderTexture.updatePeriod = _targetCRTUpdateRate;
#endif
                if (customRenderTexture.name.Contains("Color"))
                {
                    if (outputDebugLogs)
                    {
                        Debug.Log($"{GetPrefix(nameof(EnableCrts))} DMX Color: " + customRenderTexture.name);
                    }
#if UDONSHARP
                    VRCShader.SetGlobalTexture(_Udon_DMXGridRenderTexture, customRenderTexture);
#else
                    Shader.SetGlobalTexture(_Udon_DMXGridRenderTexture, rt, RenderTextureSubElement.Default);
#endif
                }
                else if (customRenderTexture.name.Contains("Movement"))
                {
                    if (outputDebugLogs)
                    {
                        Debug.Log($"{GetPrefix(nameof(EnableCrts))} DMX Movement: " + customRenderTexture.name);
                    }
#if UDONSHARP
                    VRCShader.SetGlobalTexture(_Udon_DMXGridRenderTextureMovement, customRenderTexture);
#else
                    Shader.SetGlobalTexture(_Udon_DMXGridRenderTextureMovement, rt, RenderTextureSubElement.Default);
#endif
                }
                else if (customRenderTexture.name.Contains("Spin"))
                {
                    if (outputDebugLogs)
                    {
                        Debug.Log($"{GetPrefix(nameof(EnableCrts))} DMX Spin Timings: " + customRenderTexture.name);
                    }
#if UDONSHARP
                    VRCShader.SetGlobalTexture(_Udon_DMXGridSpinTimer, customRenderTexture);
#else
                    Shader.SetGlobalTexture(_Udon_DMXGridSpinTimer, rt, RenderTextureSubElement.Default);
#endif
                }
                else if (customRenderTexture.name.Contains("Strobe"))
                {
                    if (customRenderTexture.name.Contains("Timings"))
                    {
                        if (outputDebugLogs)
                        {
                            Debug.Log($"{GetPrefix(nameof(EnableCrts))} DMX Strobe Timings: " + customRenderTexture.name);
                        }
#if UDONSHARP
                        VRCShader.SetGlobalTexture(_Udon_DMXGridStrobeTimer, customRenderTexture);
#else
                        Shader.SetGlobalTexture(_Udon_DMXGridStrobeTimer, rt, RenderTextureSubElement.Default);
#endif
                    }
                    else
                    {
                        //Debug.Log($"{GetPrefix(nameof(EnableCrts))} Setting Strobe Output");
                        if (delayStrobeForGI)
                        {
                            if (customRenderTexture.name.Contains("Delay-Final") && DMXMode != LEGACY_MODE)
                            {
#if UDONSHARP
                                if (outputDebugLogs)
                                {
                                    Debug.Log($"{GetPrefix(nameof(EnableCrts))} DMX Strobe Output: " + customRenderTexture.name);
                                }
                                VRCShader.SetGlobalTexture(_Udon_DMXGridStrobeOutput, customRenderTexture);
#else
                                Shader.SetGlobalTexture(_Udon_DMXGridStrobeOutput, rt, RenderTextureSubElement.Default);
#endif
                            }
                            else if (DMXMode == LEGACY_MODE)
                            {
#if UDONSHARP
                                if (outputDebugLogs)
                                {
                                    Debug.Log($"{GetPrefix(nameof(EnableCrts))} DMX Strobe Output: " + customRenderTexture.name);
                                }
                                VRCShader.SetGlobalTexture(_Udon_DMXGridStrobeOutput, customRenderTexture);
#else
                                Shader.SetGlobalTexture(_Udon_DMXGridStrobeOutput, rt, RenderTextureSubElement.Default);
#endif  
                            }
                        }
                        else
                        {
                            if (!customRenderTexture.name.Contains("Delay"))
                            {           
#if UDONSHARP
                                if (outputDebugLogs)
                                {
                                    Debug.Log($"{GetPrefix(nameof(EnableCrts))} Strobe Output: " + customRenderTexture.name);
                                }
                                VRCShader.SetGlobalTexture(_Udon_DMXGridStrobeOutput, customRenderTexture);
#else
                                Shader.SetGlobalTexture(_Udon_DMXGridStrobeOutput, rt, RenderTextureSubElement.Default);
#endif
                            }
                        }
                    }
                }
            }
        }
        
        
        
        private void DisableCrts(CustomRenderTexture[] customRenderTextures)
        {
            foreach(var customRenderTexture in customRenderTextures)
            {
                customRenderTexture.updateMode = CustomRenderTextureUpdateMode.OnDemand;
            }
        }
        
        public void _CheckDMX()
        {
            if(isUsingDMX)
            {
                switch(DMXMode)
                {
                    case HORIZONTAL_MODE:
                        EnableCrts(DMX_CRTS_Horizontal);
                        DisableCrts(DMX_CRTS_Vertical);
                        DisableCrts(DMX_CRTS_Legacy);
                        break;
                    case VERTICAL_MODE:
                        DisableCrts(DMX_CRTS_Horizontal);
                        EnableCrts(DMX_CRTS_Vertical);
                        DisableCrts(DMX_CRTS_Legacy);
                        break;
                    case LEGACY_MODE:
                        DisableCrts(DMX_CRTS_Horizontal);
                        DisableCrts(DMX_CRTS_Vertical);
                        EnableCrts(DMX_CRTS_Legacy);
                        break;
                    default:
                        DisableCrts(DMX_CRTS_Horizontal);
                        DisableCrts(DMX_CRTS_Vertical);
                        DisableCrts(DMX_CRTS_Legacy);
                        break;
                }
            }
            else
            {
                DisableCrts(DMX_CRTS_Horizontal);
                DisableCrts(DMX_CRTS_Vertical);
                DisableCrts(DMX_CRTS_Legacy);
            }
        }

        public void _SetDMXHorizontal()
        {
            if(isUsingDMX)
            {
                DMXMode = HORIZONTAL_MODE;
                _CheckDMX();
            }
        }
        
        public void _SetDMXVertical()
        {
            if(isUsingDMX)
            {
                DMXMode = VERTICAL_MODE;
                _CheckDMX();
            }
        }
        
        public void _SetDMXLegacy()
        {
            if(isUsingDMX)
            {
                DMXMode = LEGACY_MODE;
                _CheckDMX();
            }
        }
        
        public void _CheckAudioLink()
        {
            if(isUsingAudioLink)
            {
                EnableCrts(AudioLink_CRTs);
            }
            else
            {
                DisableCrts(AudioLink_CRTs);
            }
        }
        #endregion

        private void ApplyIfPropertyExists(Material material, int nameId, Texture texture)
        {
            if (material.HasProperty(nameId))
            {
                material.SetTexture(nameId, texture);
            }
        }

        #region Apply Keyword Helpers
        private void ApplyKeywordIfPropertyExists(Material material, int propertyId, string keyword)
        {
            ApplyKeywordIfPropertyExists(material, propertyId, keyword, material.GetInt(propertyId));
        }
        
        private void ApplyKeywordIfPropertyExists(Material material, int propertyId, string keyword, int status)
        {
            ApplyKeywordIfPropertyExists(material, propertyId, keyword, status == 1);
        }
        
        private void ApplyKeywordIfPropertyExists(Material material, int propertyId, string keyword, byte status)
        {
            ApplyKeywordIfPropertyExists(material, propertyId, keyword, status == 1);
        }
        
        private void ApplyKeywordIfPropertyExists(Material material, int propertyId, string keyword, bool status)
        {
            if (material.HasProperty(propertyId))
            {
                SetKeyword(material, keyword, status);
            }
        }
        
        /// <summary>
        /// Set keyword status on material
        /// </summary>
        /// <param name="material"></param>
        /// <param name="keyword"></param>
        /// <param name="status"></param>
        private void SetKeyword(Material material, string keyword, bool status)
        {
            if (status)
            {
                material.EnableKeyword(keyword);
            } 
            else 
            {
                material.DisableKeyword(keyword);
            }
        }
        #endregion

        public void _ForceUpdateVideoSampleTexture()
        {
            if (videoSampleTargetTexture == null) return;
            
            SetVideoSampleTextures(_samplingTexture, videoSampleTargetTexture, 
                laserMaterials, fixtureMaterials, discoBallMaterials, projectionMaterials, volumetricMaterials);
        }
        
        public void _ForceClearVideoSampleTextures()
        {
            SetVideoSampleTextures(_samplingTexture, null, 
                laserMaterials, fixtureMaterials, discoBallMaterials, projectionMaterials, volumetricMaterials);
        }

        private void SetVideoSampleTextures(int nameId, Texture texture, params Material[][] materialArrays)
        {
            foreach (var materialArray in materialArrays)
            {
                foreach (var material in materialArray)
                {
                    ApplyIfPropertyExists(material, nameId, texture);
                }
            }
        }
        
        #region SetIntensity
        public void _SetFinalIntensity()
        {
            fixtureIntensityMax = masterSlider.value;
            volumetricIntensityMax = masterSlider.value;
            projectionIntensityMax = masterSlider.value;
            discoballIntensityMax = masterSlider.value;
            laserIntensityMax = masterSlider.value;
            
            _SetFixtureIntensity();
            _SetVolumetricIntensity();
            _SetProjectionIntensity();
            _SetDiscoBallIntensity();
            _SetLaserIntensity();
            
            var text = Mathf.Round(masterSlider.value * 100.0f).ToString(CultureInfo.InvariantCulture);
            
            SetTextSafe(masterSliderText, text);
            SetTextSafe(masterSliderTextPro, text);
        }

        public void _SetFixtureIntensity()
        {
            foreach(var material in fixtureMaterials)
            {
                if (material == null) continue;
                
                material.SetFloat(_universalIntensity, Mathf.Lerp(0.0f, fixtureIntensityMax, fixtureSlider.value));
            }
            var text = Mathf.Round(fixtureSlider.value * 100.0f).ToString(CultureInfo.InvariantCulture);
            
            SetTextSafe(fixtureSliderText, text);
            SetTextSafe(fixtureSliderTextPro, text);
        }

        public void _SetVolumetricIntensity()
        {
            foreach(var material in volumetricMaterials)
            {
                if (material == null) continue;
                
                material.SetFloat(_universalIntensity, Mathf.Lerp(0.0f, volumetricIntensityMax, volumetricSlider.value));
            }
            
            var text = Mathf.Round(volumetricSlider.value * 100.0f).ToString(CultureInfo.InvariantCulture);
            
            SetTextSafe(volumetricSliderText, text);
            SetTextSafe(volumetricSliderTextPro, text);
        }

        public void _SetProjectionIntensity()
        {
            foreach(var material in projectionMaterials)
            {
                if (material == null) continue;
                
                material.SetFloat(_universalIntensity, Mathf.Lerp(0.0f, projectionIntensityMax, projectionSlider.value));
            }
            
            var text = Mathf.Round(projectionSlider.value * 100.0f).ToString(CultureInfo.InvariantCulture);
            
            SetTextSafe(projectionSliderText, text);
            SetTextSafe(projectionSliderTextPro, text);
        }

        public void _SetDiscoBallIntensity()
        {
            foreach(var material in discoBallMaterials)
            {
                if (material == null) continue;
                
                material.SetFloat(_universalIntensity, Mathf.Lerp(0.0f, discoballIntensityMax, discoBallSlider.value));
            }
            
            var text = Mathf.Round(discoBallSlider.value * 100.0f).ToString(CultureInfo.InvariantCulture);
            
            SetTextSafe(discoBallSliderText, text);
            SetTextSafe(discoBallSliderTextPro, text);
        }

        public void _SetLaserIntensity()
        {
            foreach(var material in laserMaterials)
            {
                if (material == null) continue;
                
                material.SetFloat(_universalIntensity, Mathf.Lerp(0.0f, laserIntensityMax, laserSlider.value));
            }
            
            var text = Mathf.Round(laserSlider.value * 100.0f).ToString(CultureInfo.InvariantCulture);
            
            SetTextSafe(laserSliderText, text);
            SetTextSafe(laserSliderTextPro, text);
        }
        
        public void _SetBloomIntensity()
        {
            if (bloomAnimator != null)
            {
                bloomAnimator.SetFloat("BloomIntensity", bloomSlider.value);
                
                var text = Mathf.Round(bloomSlider.value * 100.0f).ToString(CultureInfo.InvariantCulture);
                
                SetTextSafe(bloomSliderText, text);
                SetTextSafe(bloomSliderTextPro, text);
            }
            else
            {
                bloomSlider.gameObject.SetActive(false);
            }
        }
        #endregion

        private void SetVolumetricQuality()
        {
            foreach(var material in volumetricMaterials)
            {
                if (material == null) continue;
                if (volumetricQuality == VolumetricQualityModes.High)
                {
                    material.SetOverrideTag("RenderType", "Transparent");
                    material.DisableKeyword("_ALPHATEST_ON");  
                    //target.SetInt("_BlendSrc", 1);
                    material.SetInt("_BlendDst", 1);
                    material.SetInt("_ZWrite", 0);
                    material.SetInt("_AlphaToCoverage", 0);
                    material.SetInt("_RenderMode", 0);
                    material.SetInt("_HQMode", 1);
                    ApplyKeywordIfPropertyExists(material, PropertyToID("_MAGIC_NOISE_ON_MED"), "_MAGIC_NOISE_ON_MED");
                    ApplyKeywordIfPropertyExists(material, PropertyToID("_MAGIC_NOISE_ON_HIGH"), "_MAGIC_NOISE_ON_HIGH");
                    ApplyKeywordIfPropertyExists(material, PropertyToID("_UseDepthLight"), "_USE_DEPTH_LIGHT");
                    ApplyKeywordIfPropertyExists(material, PropertyToID("_PotatoMode"), "_POTATO_MODE_ON");
                    ApplyKeywordIfPropertyExists(material, PropertyToID("_HQMode"), "_HQ_MODE");
                    //SetKeyword(target, "_2D_NOISE_ON", (Mathf.FloorToInt(target.GetInt("_2D_NOISE_ON"))) == 1 ? true : false);
                    material.renderQueue = 3002;
                }
                else if(volumetricQuality == VolumetricQualityModes.Medium) 
                {
                    material.SetOverrideTag("RenderType", "Transparent");
                    material.DisableKeyword("_ALPHATEST_ON");  
                    //target.SetInt("_BlendSrc", 1);
                    material.SetInt("_BlendDst", 1);
                    material.SetInt("_ZWrite", 0);
                    material.SetInt("_AlphaToCoverage", 0);
                    material.SetInt("_RenderMode", 1);
                    material.SetInt("_HQMode", 0);
                    ApplyKeywordIfPropertyExists(material, PropertyToID("_MAGIC_NOISE_ON_MED"), "_MAGIC_NOISE_ON_MED");
                    ApplyKeywordIfPropertyExists(material, PropertyToID("_MAGIC_NOISE_ON_HIGH"), "_MAGIC_NOISE_ON_HIGH");
                    ApplyKeywordIfPropertyExists(material, PropertyToID("_UseDepthLight"), "_USE_DEPTH_LIGHT");
                    ApplyKeywordIfPropertyExists(material, PropertyToID("_PotatoMode"), "_POTATO_MODE_ON");
                    ApplyKeywordIfPropertyExists(material, PropertyToID("_HQMode"), "_HQ_MODE");
                    //SetKeyword(target, "_2D_NOISE_ON", (Mathf.FloorToInt(target.GetInt("_2D_NOISE_ON"))) == 1 ? true : false);
                    material.renderQueue = 3002;
                }
                else
                {
                    material.SetOverrideTag("RenderType", "Opaque");
                    material.EnableKeyword("_ALPHATEST_ON");
                    //target.SetInt("_BlendSrc", 0);
                    material.SetInt("_BlendDst", 0);
                    material.SetInt("_ZWrite", 1);
                    material.SetInt("_AlphaToCoverage", 1);
                    material.SetInt("_RenderMode", 2);
                    material.SetInt("_HQMode", 0);
                    ApplyKeywordIfPropertyExists(material, PropertyToID("_MAGIC_NOISE_ON_MED"), "_MAGIC_NOISE_ON_MED");
                    ApplyKeywordIfPropertyExists(material, PropertyToID("_MAGIC_NOISE_ON_HIGH"), "_MAGIC_NOISE_ON_HIGH");
                    ApplyKeywordIfPropertyExists(material, PropertyToID("_UseDepthLight"), "_USE_DEPTH_LIGHT");
                    ApplyKeywordIfPropertyExists(material, PropertyToID("_PotatoMode"), "_POTATO_MODE_ON");
                    ApplyKeywordIfPropertyExists(material, PropertyToID("_HQMode"), "_HQ_MODE");
                    //SetKeyword(target, "_2D_NOISE_ON", (Mathf.FloorToInt(target.GetInt("_2D_NOISE_ON"))) == 1 ? true : false);
                    material.renderQueue = 2452;
                }
            }
        }
        
        private void SetBlinderProjectionQuality()
        {
            foreach(var material in projectionMaterials)
            {
                if (material == null) continue;
                if (material.name.Contains("Blinder"))
                {
                    if (blinderProjectionQuality == DefaultQualityModes.High) 
                    {
                        material.SetOverrideTag("RenderType", "Transparent");
                        material.DisableKeyword("_ALPHATEST_ON");  
                        //target.SetInt("_BlendSrc", 1);
                        material.SetInt("_BlendDst", 1);
                        material.SetInt("_ZWrite", 0);
                        material.SetInt("_AlphaToCoverage", 0);
                        material.SetInt("_RenderMode", 1);
                        material.renderQueue = 3001;
                    }
                    else
                    {
                        material.SetOverrideTag("RenderType", "Opaque");
                        material.EnableKeyword("_ALPHATEST_ON");
                        //target.SetInt("_BlendSrc", 0);
                        material.SetInt("_BlendDst", 0);
                        material.SetInt("_ZWrite", 1);
                        material.SetInt("_AlphaToCoverage", 1);
                        material.SetInt("_RenderMode", 2);
                        material.renderQueue = 2451;
                    }
                }
            }
        }
        
        private void SetParProjectionQuality()
        {
            foreach(var material in projectionMaterials)
            {
                if (material == null) continue;
                if (material.name.Contains("Par"))
                {
                    if(parProjectionQuality == DefaultQualityModes.High) 
                    {
                        material.SetOverrideTag("RenderType", "Transparent");
                        material.DisableKeyword("_ALPHATEST_ON");  
                        //target.SetInt("_BlendSrc", 1);
                        material.SetInt("_BlendDst", 1);
                        material.SetInt("_ZWrite", 0);
                        material.SetInt("_AlphaToCoverage", 0);
                        material.SetInt("_RenderMode", 1);
                        material.renderQueue = 3001;
                    }
                    else
                    {
                        material.SetOverrideTag("RenderType", "Opaque");
                        material.EnableKeyword("_ALPHATEST_ON");
                        //target.SetInt("_BlendSrc", 0);
                        material.SetInt("_BlendDst", 0);
                        material.SetInt("_ZWrite", 1);
                        material.SetInt("_AlphaToCoverage", 1);
                        material.SetInt("_RenderMode", 2);
                        material.renderQueue = 2451;
                    }
                }
            }
        }
        
        private void SetOtherProjectionQuality()
        {
            foreach(var material in projectionMaterials)
            {
                if (material == null) continue;
                if (!material.name.Contains("Par") && !material.name.Contains("Blinder"))
                {
                    if(otherProjectionQuality == DefaultQualityModes.High) 
                    {
                        material.SetOverrideTag("RenderType", "Transparent");
                        material.DisableKeyword("_ALPHATEST_ON");  
                        //target.SetInt("_BlendSrc", 1);
                        material.SetInt("_BlendDst", 1);
                        material.SetInt("_ZWrite", 0);
                        material.SetInt("_AlphaToCoverage", 0);
                        material.SetInt("_RenderMode", 1);
                        material.renderQueue = 3001;
                    }
                    else
                    {
                        material.SetOverrideTag("RenderType", "Opaque");
                        material.EnableKeyword("_ALPHATEST_ON");
                        //target.SetInt("_BlendSrc", 0);
                        material.SetInt("_BlendDst", 0);
                        material.SetInt("_ZWrite", 1);
                        material.SetInt("_AlphaToCoverage", 1);
                        material.SetInt("_RenderMode", 2);
                        material.renderQueue = 2451;
                    }
                }
            }
        }

        private void SetDiscoballQuality()
        {
            foreach(var material in discoBallMaterials)
            {
                if (material == null) continue;
                if (discoballQuality == DefaultQualityModes.High) 
                {
                    material.SetOverrideTag("RenderType", "Transparent");
                    material.DisableKeyword("_ALPHATEST_ON");  
                    //target.SetInt("_BlendSrc", 1);
                    material.SetInt("_BlendDst", 1);
                    material.SetInt("_ZWrite", 0);
                    material.SetInt("_AlphaToCoverage", 0);
                    material.SetInt("_RenderMode", 1);
                    material.renderQueue = 3001;
                }
                else
                {
                    material.SetOverrideTag("RenderType", "Opaque");
                    material.EnableKeyword("_ALPHATEST_ON");
                    //target.SetInt("_BlendSrc", 0);
                    material.SetInt("_BlendDst", 0);
                    material.SetInt("_ZWrite", 1);
                    material.SetInt("_AlphaToCoverage", 1);
                    material.SetInt("_RenderMode", 2);
                    material.renderQueue = 2451;
                }
            }
        }
        
        private void SetLensFlareQuality()
        {
            foreach(var material in fixtureMaterials)
            {
                if (material == null) continue;
                if (material.name.Contains("Flare"))
                {
                    if(lensFlareQuality == DefaultQualityModes.High) 
                    {
                        material.SetOverrideTag("RenderType", "Transparent");
                        material.DisableKeyword("_ALPHATEST_ON");  
                        //target.SetInt("_BlendSrc", 1);
                        material.SetInt("_BlendDst", 1);
                        material.SetInt("_ZWrite", 0);
                        material.SetInt("_AlphaToCoverage", 0);
                        material.SetInt("_RenderMode", 1);
                        material.renderQueue = 3001;
                    }
                    else
                    {
                        material.SetOverrideTag("RenderType", "Opaque");
                        material.EnableKeyword("_ALPHATEST_ON");
                        //target.SetInt("_BlendSrc", 0);
                        material.SetInt("_BlendDst", 0);
                        material.SetInt("_ZWrite", 1);
                        material.SetInt("_AlphaToCoverage", 1);
                        material.SetInt("_RenderMode", 2);
                        material.renderQueue = 2451;
                    }
                }
            }
        }
    
#if !COMPILER_UDONSHARP && UNITY_EDITOR
        private static List<GameObject> GetAllObjectsOnlyInScene()
        {
            var objectsInScene = new List<GameObject>();

            foreach (var obj in Resources.FindObjectsOfTypeAll(typeof(GameObject)) as GameObject[])
            {
                if (!EditorUtility.IsPersistent(obj.transform.root.gameObject) && !(obj.hideFlags == HideFlags.NotEditable || obj.hideFlags == HideFlags.HideAndDontSave))
                    objectsInScene.Add(obj);
            }

            return objectsInScene;
        }

        public void _GetNewMaterials()
        {
            var sceneObjects = GetAllObjectsOnlyInScene();
            var freshFixtureMats = new List<Material>(fixtureMaterials);
            var freshVolumetricMats = new List<Material>(volumetricMaterials);
            var freshProjectionMats = new List<Material>(projectionMaterials);
            
            foreach(var obj in sceneObjects)
            {
                if (!obj.TryGetComponent<MeshRenderer>(out var meshRenderer)) continue;
                
                if (obj.name.Contains("Fixture") && (obj.name.Contains("Lamp") || obj.name.Contains("Mesh")))
                {
                    if (!freshFixtureMats.Contains(meshRenderer.sharedMaterial) && (meshRenderer.sharedMaterial.shader.FindPropertyIndex("_Band") != -1 || meshRenderer.sharedMaterial.shader.FindPropertyIndex("_DMXChannel") != -1))
                    {
                        freshFixtureMats.Add(meshRenderer.sharedMaterial);
                    }
                }
                else if (obj.name.Contains("Volumetric") && (meshRenderer.sharedMaterial.shader.FindPropertyIndex("_Band") != -1 || meshRenderer.sharedMaterial.shader.FindPropertyIndex("_DMXChannel") != -1))
                {
                    if (!freshVolumetricMats.Contains(meshRenderer.sharedMaterial))
                    {
                        freshVolumetricMats.Add(meshRenderer.sharedMaterial);
                    }
                }
                else if (obj.name.Contains("Projection") && (meshRenderer.sharedMaterial.shader.FindPropertyIndex("_Band") != -1 || meshRenderer.sharedMaterial.shader.FindPropertyIndex("_DMXChannel") != -1))
                {
                    if (!freshProjectionMats.Contains(meshRenderer.sharedMaterial))
                    {
                        freshProjectionMats.Add(meshRenderer.sharedMaterial);
                    }
                }
            }

            fixtureMaterials = freshFixtureMats.ToArray();
            volumetricMaterials = freshVolumetricMats.ToArray();
            projectionMaterials = freshProjectionMats.ToArray();
            
            if (PrefabUtility.IsPartOfAnyPrefab(this))
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(this);
            }
        }
#endif
    }
}