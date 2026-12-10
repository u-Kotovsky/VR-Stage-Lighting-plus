using UnityEngine;

#if UDONSHARP
using UdonSharp;
using VRC.SDKBase;
using VRC.Udon;
#endif

#if UNITY_EDITOR && !COMPILER_UDONSHARP
using UnityEditor;

#if UDONSHARP
using UdonSharpEditor;
using VRC.Udon.Common;
using VRC.Udon.Common.Interfaces;
#endif

#endif
namespace VRSL
{
#if UDONSHARP
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
#endif
    public class VRStageLighting_AudioLink_Laser : 
#if UDONSHARP
        UdonSharpBehaviour
#else
        MonoBehaviour
#endif
    {
        [Header("Audio Link Settings")]
        [SerializeField,
         Tooltip("Enable or disable Audio Link Reaction for this fixture.")
#if UDONSHARP
        ,FieldChangeCallback(nameof(EnableAudioLink))
#endif
        ]
        private bool enableAudioLink;

        [SerializeField,
         Tooltip("The frequency band of the spectrum to react to.")
#if UDONSHARP
        ,FieldChangeCallback(nameof(Band))
#endif
        ]
        private AudioLinkBandState band;


        [SerializeField, Range(0, 31),
         Tooltip("The level of delay to add to the reaction.")
#if UDONSHARP
        ,FieldChangeCallback(nameof(Delay))
#endif
        ]
        private int delay;


        [SerializeField, Range(1.0f, 15.0f),
         Tooltip("Multiplier for the sensitivity of the reaction.")
#if UDONSHARP
        ,FieldChangeCallback(nameof(BandMultiplier))
#endif
        ]
        private float bandMultiplier = 1.0f;


        [SerializeField,
         Tooltip("Enable Color Chord tinting of the light emission.")
#if UDONSHARP
        ,FieldChangeCallback(nameof(ColorChord))
#endif
        ]
        private bool enableColorChord;

        [Header("General Settings")]
        [SerializeField, Range(0, 1),
         Tooltip("Sets the overall intensity of the shader. Good for animating or scripting effects related to intensity. Its max value is controlled by Final Intensity.")
#if UDONSHARP
        ,FieldChangeCallback(nameof(GlobalIntensity))
#endif
        ]
        private float globalIntensity = 1; 

        [SerializeField, Range(0, 1),
         Tooltip("Sets the maximum brightness value of Global Intensity. Good for personalized settings of the max brightness of the shader by other users via UI.")
#if UDONSHARP
        ,FieldChangeCallback(nameof(FinalIntensity))
#endif
        ]
        private float finalIntensity = 1;


        [SerializeField, ColorUsage(false, false),
         Tooltip("The main color of the light.")
#if UDONSHARP
            ,FieldChangeCallback(nameof(LightColorTint))
#endif
        ]
        private Color lightColorTint = Color.white * 2.0f;


        [SerializeField,
         Tooltip("Check this box if you wish to sample separate texture for the color. The color will be influenced by the intensity of the original emission color! The texture is set in the shader itself.")
#if UDONSHARP
            ,FieldChangeCallback(nameof(ColorTextureSampling))
#endif
        ]
        private bool enableColorTextureSampling;

        [SerializeField,
         Tooltip("Check this box if you wish to use traditional color sampling instead of white to black conversion")
#if UDONSHARP
            ,FieldChangeCallback(nameof(TraditionalColorTextureSampling))
#endif
        ]
        private bool traditionalColorTextureSampling;

        [SerializeField,
         Tooltip("The UV coordinates to sample the color from on the texture.")
#if UDONSHARP
            ,FieldChangeCallback(nameof(TextureSamplingCoordinates))
#endif
        ]
        private Vector2 textureSamplingCoordinates = new Vector2(0.5f, 0.5f);

        
        [SerializeField,
         Tooltip("Check this box if you wish to enable AudioLink Theme colors.")
#if UDONSHARP
            ,FieldChangeCallback(nameof(ThemeColorSampling))
#endif
        ]
        private bool enableThemeColorSampling;


        [SerializeField, Range(1, 4),
         Tooltip("Theme Color to Sample from.")
#if UDONSHARP
            ,FieldChangeCallback(nameof(ThemeColorTarget))
#endif
        ]
        private int themeColorTarget = 1;

        [SerializeField, Range(-3.75f, 20.0f),
         Tooltip("Controls the radius of the laser cone.")
#if UDONSHARP
            ,FieldChangeCallback(nameof(ConeWidth))
#endif
        ]
        private float coneWidth = 2.5f;

        [SerializeField, Range(-0.5f, 5.0f),
         Tooltip("Controls the length of the laser cone")
#if UDONSHARP
            ,FieldChangeCallback(nameof(ConeLength))
#endif
        ]
        private float coneLength = 8.5f; 

        [SerializeField, Range(0.0f, 1.999f),
         Tooltip("Controls how flat or round the cone is.")
#if UDONSHARP
            ,FieldChangeCallback(nameof(ConeFlatness))
#endif
        ]
        private float coneFlatness;

        [SerializeField, Range(-90.0f, 90.0f),
         Tooltip("X rotation coffset for cone")
#if UDONSHARP
            ,FieldChangeCallback(nameof(ConeXRotation))
#endif
        ]
        private float coneXRotation; 

        [SerializeField, Range(-90.0f, 90.0f),
         Tooltip("Y rotation offset for cone")
#if UDONSHARP
            ,FieldChangeCallback(nameof(ConeYRotation))
#endif
        ]
        private float coneYRotation;

        [SerializeField, Range(-90.0f, 90.0f),
         Tooltip("Z rotation offset for cone")
#if UDONSHARP
            ,FieldChangeCallback(nameof(ConeZRotation))
#endif
        ]
        private float coneZRotation;  

        [SerializeField, Range(4.0f, 68f),
         Tooltip("Number of laser beams in cone")
#if UDONSHARP
            ,FieldChangeCallback(nameof(LaserCount))
#endif
        ]
        private int laserCount = 14;  

        [SerializeField, Range(0.003f, 0.25f),
         Tooltip("Controls how thick/thin the lasers are")
#if UDONSHARP
            ,FieldChangeCallback(nameof(LaserThickness))
#endif
        ]
        private float laserThickness = 0.125f; 

        [SerializeField, Range(-1.0f, 1.0f),
         Tooltip("Controls the speed of laser scroll animation. Negative goes left, positive goes right, 0 means no scroll")
#if UDONSHARP
            ,FieldChangeCallback(nameof(LaserScroll))
#endif
        ]
        private float laserScroll; 


        [Header("Mesh Settings")]
        [Tooltip ("The meshes used to make up the light. You need atleast 1 mesh in this group for the script to work properly.")]
        public MeshRenderer[] objRenderers;
        
        private MaterialPropertyBlock _props;

        [HideInInspector]
        public bool foldout;

        public bool EnableAudioLink
        {
            get => enableAudioLink;
            set
            {
                enableAudioLink = value;
                _UpdateInstancedProperties(true);
            }
        }

        public bool ColorChord
        {
            get => enableColorChord;
            set
            {
                enableColorChord = value;
                _UpdateInstancedProperties(true);
            }
        }

        public AudioLinkBandState Band
        {
            get => band;
            set
            {
                band = value;
                _UpdateInstancedProperties(true);
            }
        }
        public int Delay
        {
            get => delay;
            set
            {
                delay = value;
                _UpdateInstancedProperties(true);
            }
        }
        public float BandMultiplier
        {
            get => bandMultiplier;
            set
            {
                bandMultiplier = value;
                _UpdateInstancedProperties(true);
            }
        }
        public Color LightColorTint
        {
            get => lightColorTint;
            set
            {
                lightColorTint = value;
                _UpdateInstancedProperties(true);
            }
        }
        public float ConeWidth
        {
            get => coneWidth;
            set
            {
                coneWidth = value;
                _UpdateInstancedProperties(true);
            }
        }
        public float ConeLength
        {
            get => coneLength;
            set
            {
                coneLength = value;
                _UpdateInstancedProperties(true);
            }
        }
        public float GlobalIntensity
        {
            get => globalIntensity;
            set
            {
                globalIntensity = value;
                _UpdateInstancedProperties(true);
            }
        }
        public float FinalIntensity
        {
            get => finalIntensity;
            set
            {
                finalIntensity = value;
                _UpdateInstancedProperties(true);
            }
        }
        
        public float ConeFlatness
        {
            get => coneFlatness;
            set
            {
                coneFlatness = value;
                _UpdateInstancedProperties(true);
            }
        }
        public float ConeXRotation
        {
            get => coneXRotation;
            set
            {
                coneXRotation = value;
                _UpdateInstancedProperties(true);
            }
        }
        public float ConeYRotation
        {
            get => coneYRotation;
            set
            {
                coneYRotation = value;
                _UpdateInstancedProperties(true);
            }
        }
        public float ConeZRotation
        {
            get => coneZRotation;
            set
            {
                coneZRotation = value;
                _UpdateInstancedProperties(true);
            }
        }
        public int LaserCount
        {
            get => laserCount;
            set
            {
                laserCount = value;
                _UpdateInstancedProperties(true);
            }
        }
        public float LaserThickness
        {
            get => laserThickness;
            set
            {
                laserThickness = value;
                _UpdateInstancedProperties(true);
            }
        }
        public float LaserScroll
        {
            get => laserScroll;
            set
            {
                laserScroll = value;
                _UpdateInstancedProperties(true);
            }
        }
        public bool ColorTextureSampling
        {
            get => enableColorTextureSampling;
            set
            {
                enableColorTextureSampling = value;
                _UpdateInstancedProperties(true);
            }
        }
        public bool TraditionalColorTextureSampling
        {
            get => traditionalColorTextureSampling;
            set
            {
                traditionalColorTextureSampling = value;
                _UpdateInstancedProperties(true);
            }
        }
        public Vector2 TextureSamplingCoordinates
        {
            get => textureSamplingCoordinates;
            set
            {
                textureSamplingCoordinates = value;
                _UpdateInstancedProperties(true);
            }
        }

        public bool ThemeColorSampling
        {
            get => enableThemeColorSampling;
            set
            {
                enableThemeColorSampling = value;
                _UpdateInstancedProperties(true);
            }
        }
        public int ThemeColorTarget
        {
            get => themeColorTarget;
            set
            {
                themeColorTarget = value;
                _UpdateInstancedProperties(true);
            }
        }
        
        private void OnEnable() => Init(true);

        private void Start() => Init(true);
        
        public void _UpdateInstancedProperties(bool withAudioLink)
        {
            if (objRenderers == null || objRenderers.Length <= 0)
            {
                Debug.LogError("Please add at least one fixture renderer.");
                return;
            }
            
            _props = new MaterialPropertyBlock();
            
            //AudioLink Stuff
            _props.SetFloat("_EnableAudioLink", withAudioLink && enableAudioLink ? 1.0f : 0.0f);
            _props.SetInt("_EnableColorChord", withAudioLink && enableColorChord ? 1 : 0);
            //props.SetFloat("_NumBands", spectrumBands.Length);
            _props.SetFloat("_Delay", delay);
            _props.SetFloat("_BandMultiplier", bandMultiplier);
            int bandInteger = (int)band;
            float bandFloat = 1.0f * bandInteger;
            _props.SetFloat("_Band", bandFloat);
            //Color Texture Sampling
            _props.SetFloat("_TextureColorSampleX", textureSamplingCoordinates.x);
            _props.SetFloat("_TextureColorSampleY", textureSamplingCoordinates.y);
            _props.SetInt("_EnableColorTextureSample", enableColorTextureSampling ? 1 : 0);
            _props.SetInt("_UseTraditionalSampling", traditionalColorTextureSampling ? 1 : 0);
            _props.SetInt("_EnableThemeColorSampling", enableThemeColorSampling ? 1 : 0);
            _props.SetInt("_ThemeColorTarget", themeColorTarget);
            //General Light Stuff
            _props.SetColor("_Emission", lightColorTint);
            _props.SetFloat("_VertexConeWidth", coneWidth);
            _props.SetFloat("_GlobalIntensity", globalIntensity);
            _props.SetFloat("_FinalIntensity", finalIntensity);
            _props.SetFloat("_VertexConeLength", coneLength);
            _props.SetFloat("_ZConeFlatness", coneFlatness);
            _props.SetFloat("_XRotation", coneXRotation);
            _props.SetFloat("_YRotation", coneYRotation);
            _props.SetFloat("_ZRotation", coneZRotation);
            _props.SetInt("_LaserCount", laserCount);
            _props.SetFloat("_LaserThickness", laserThickness);
            _props.SetFloat("_Scroll", laserScroll);
            
            foreach (var meshRenderer in objRenderers)
            {
                meshRenderer.SetPropertyBlock(_props);
            }
        }

        private void Init(bool withAudioLink)
        {
            if (objRenderers == null || objRenderers.Length <= 0)
            {
                Debug.LogError("Please add at least one fixture renderer.");
                return;
            }
            
            _UpdateInstancedProperties(withAudioLink);
        }

        #if !COMPILER_UDONSHARP && UNITY_EDITOR
        private void OnValidate()
        {
            Event e = Event.current;
    
            if (e != null)
            {
                if (e.type == EventType.ExecuteCommand && e.commandName == "Duplicate")
                {
                    Init(false);
                }
            }
        }
        #endif
    }
}
