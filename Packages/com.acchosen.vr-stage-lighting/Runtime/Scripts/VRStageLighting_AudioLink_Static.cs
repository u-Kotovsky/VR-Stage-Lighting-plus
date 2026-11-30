using UnityEngine;
using UnityEngine.Animations;
#if UDONSHARP
using UdonSharp;
using VRC.SDKBase;
using VRC.Udon;
#endif
#if !COMPILER_UDONSHARP && UNITY_EDITOR
using UnityEditor;
#if UDONSHARP
using UdonSharpEditor;
//using VRC.Udon;
using VRC.Udon.Common;
using VRC.Udon.Common.Interfaces;
#endif
#endif

namespace VRSL
{

    public enum AudioLinkBandState
    {
        Bass,
        Low_Mids,
        High_Mids,
        Treble
    }

#if UDONSHARP
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
#endif
    public class VRStageLighting_AudioLink_Static : 
#if UDONSHARP 
        UdonSharpBehaviour
#else
        MonoBehaviour
#endif
    {
        [Header("Audio Link Settings")]
        [SerializeField, FieldChangeCallback(nameof(EnableAudioLink)),
         Tooltip("Enable or disable Audio Link Reaction for this fixture.")]
        private bool enableAudioLink;

        [SerializeField, FieldChangeCallback(nameof(Band)),
         Tooltip("The frequency band of the spectrum to react to.")]
        private AudioLinkBandState band;

        [SerializeField, FieldChangeCallback(nameof(Delay)), Range(0, 127),
         Tooltip("The level of delay to add to the reaction.")]
        private int delay;

        [SerializeField, FieldChangeCallback(nameof(BandMultiplier)), Range(1.0f, 15.0f),
         Tooltip("Multiplier for the sensitivity of the reaction.")]
        private float bandMultiplier = 1.0f;
        
        [SerializeField, FieldChangeCallback(nameof(ColorChord)),
         Tooltip("Enable Color Chord tinting of the light emission.")]
        private bool enableColorChord;
        

        [Header("General Settings")]
        [SerializeField, FieldChangeCallback(nameof(GlobalIntensity)), Range(0, 1),
         Tooltip("Sets the overall intensity of the shader. Good for animating or scripting effects related to intensity. Its max value is controlled by Final Intensity.")]
        private float globalIntensity = 1; 
        
        [SerializeField, HideInInspector, FieldChangeCallback(nameof(FinalIntensity)), Range(0, 1),
         Tooltip("Sets the maximum brightness value of Global Intensity. Good for personalized settings of the max brightness of the shader by other users via UI.")]
        public float finalIntensity = 1;

        [HideInInspector, FieldChangeCallback(nameof(FinalIntensityComponentMode)),
         Tooltip("Choose between setting the Final Intensity for all meshes, or individual meshes")]
        public bool finalIntensityComponentMode;

        [HideInInspector, FieldChangeCallback(nameof(FinalIntensityVolumetric)), Range(0, 1),
         Tooltip("Sets the maximum brightness value of Global Intensity For Volumetric Meshes Only. Good for personalized settings of the max brightness of the shader by other users via UI.")]
        public float finalIntensityVolumetric = 1;

        [HideInInspector, FieldChangeCallback(nameof(FinalIntensityProjection)), Range(0, 1),
         Tooltip("Sets the maximum brightness value of Global Intensity For Projection Meshes Only. Good for personalized settings of the max brightness of the shader by other users via UI.")]
        public float finalIntensityProjection = 1;

        [HideInInspector, FieldChangeCallback(nameof(FinalIntensityFixture)), Range(0, 1),
         Tooltip("Sets the maximum brightness value of Global Intensity For Fixture Meshes Only. Good for personalized settings of the max brightness of the shader by other users via UI.")]
        public float finalIntensityFixture = 1;

        [SerializeField, FieldChangeCallback(nameof(LightColorTint)), ColorUsage(false, true),
         Tooltip("The main color of the light.")]
        private Color lightColorTint = Color.white * 2.0f;


        [SerializeField, FieldChangeCallback(nameof(ColorTextureSampling)),
         Tooltip("Check this box if you wish to sample separate texture for the color. The color will be influenced by the intensity of the original emission color! The texture is set in the shader itself.")]
        private bool enableColorTextureSampling;

        [SerializeField, FieldChangeCallback(nameof(TraditionalColorTextureSampling)),
         Tooltip("Check this box if you wish to use traditional color sampling instead of white to black conversion")]
        private bool traditionalColorTextureSampling;
        
        [SerializeField, FieldChangeCallback(nameof(TextureSamplingCoordinates)),
         Tooltip("The UV coordinates to sample the color from on the texture.")]
        private Vector2 textureSamplingCoordinates = new Vector2(0.5f, 0.5f);

        [SerializeField, FieldChangeCallback(nameof(ThemeColorSampling)),
         Tooltip("Check this box if you wish to enable AudioLink Theme colors.")]
        private bool enableThemeColorSampling;

        [SerializeField, FieldChangeCallback(nameof(ThemeColorTarget)), Range(1, 4),
         Tooltip("Theme Color to Sample from.")]
        private int themeColorTarget = 1;
        
        [Space(5)]
        [Header("Movement Settings")]

        // [Tooltip ("Invert the pan values (Left/Right Movement) for movers.")]
        // [FieldChangeCallback(nameof(InvertPan))]
        // [SerializeField]
        // private bool invertPan;
        
        // [Tooltip ("Invert the tilt values (Up/Down Movement) for movers.")]
        // [FieldChangeCallback(nameof(InvertTilt))]
        // [SerializeField]
        // private bool invertTilt;


        // [Tooltip ("Enable this if the mover is hanging upside down.")]
        // public bool isUpsideDown;

        
        // [Tooltip ("Enable target following for a mover while in Udon mode.")]
        // public bool followTarget;


        [Tooltip ("The target for this mover to follow.")]
        public Transform targetToFollow;

        // [Tooltip ("The speed at which the target is followed, higher = slower.")]
        // public float targetFollowLerpSpeed = 20.0f;
        
        // [Tooltip ("An offset of where the mover will point at relative to the target.")]
        // public Vector3 targetOffset;

        [Space(5)]
        [Header("Fixture Settings")]

        [SerializeField, FieldChangeCallback(nameof(SpinSpeed)), Range(-10, 10),
         Tooltip("Projection Spin Speed (Udon Override Only).")]
        private float spinSpeed = 4.0f;
        
        [SerializeField, FieldChangeCallback(nameof(ProjectionSpin)),
         Tooltip("Enable projection spinning (Udon Override Only).")]
        private bool enableAutoSpin;

        /////////////////////////////////
        // [Range(0,360.0f)]
        // [Tooltip ("Tilt (Up/Down) offset/movement. Directly controls tilt when in Udon Mode.")]
        // [FieldChangeCallback(nameof(Tilt))]
        // [SerializeField]
        // private float tiltOffsetBlue = 90.0f;
        // float startTiltOffset;

        // [Range(0,360.0f)]
        // [Tooltip ("Pan (Left/Right) offset/movement. Directly controls pan when in Udon Mode; is an offset when in DMX mode.")]
        // [FieldChangeCallback(nameof(Pan))]
        // [SerializeField]
        // public float panOffsetBlueGreen = 0.0f;
        // float startPanOffset;
        ////////////////////////////////////

        [SerializeField, FieldChangeCallback(nameof(SelectGOBO)), Range(1, 8),
         Tooltip("Use this to change what projection is selected")]
        private int selectGOBO = 1;


        [Header("Mesh Settings")]
        [Tooltip ("The meshes used to make up the light. You need at least 1 mesh in this group for the script to work properly.")]
        public MeshRenderer[] objRenderers;


        [SerializeField, FieldChangeCallback(nameof(ConeWidth)), Range(0, 5.5f),
         Tooltip("Controls the radius of a mover/spot light.")]
        private float coneWidth = 2.5f;


        [SerializeField, FieldChangeCallback(nameof(ConeLength)), Range(0.001f, 10.0f),
         Tooltip("Controls the length of the cone of a mover/spot light.")]
        private float coneLength = 1.0f; 
        

        [SerializeField, FieldChangeCallback(nameof(MaxConeLength)), Range(0.275f, 10.0f),
         Tooltip("Controls the mesh length of the cone of a mover/spot light")]
        private float maxConeLength = 8.5f; 
        

        /////////////////Private Variables//////////////////
        
        private MaterialPropertyBlock _props;
        //bool enableInstancing;
        private float _targetPanAngle, _targetTiltAngle;
        private Vector3 _targetToFollowLast;
        private float[] _spectrumBands;
        private bool _wasChanged;
        
        [HideInInspector]
        public AimConstraint targetConstraint;
        [HideInInspector]
        public bool foldout;

        private void OnEnable() => Init(true);
        
        private void Start() => Init(true);
        
        public void _SetProps()
        {
            _props = new MaterialPropertyBlock();
        }

        #region Properties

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

            public float MaxConeLength
        {
            get => maxConeLength;
            set
            {
                maxConeLength = value;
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

        public bool FinalIntensityComponentMode
        {
            get => finalIntensityComponentMode;
            set
            {
                finalIntensityComponentMode = value;
                _UpdateInstancedProperties(true);
            }            
        }
        public float FinalIntensityVolumetric
        {
            get => finalIntensityVolumetric;
            set
            {
                finalIntensityVolumetric  = value;
                _UpdateInstancedProperties(true);
            }
        }

        public float FinalIntensityProjection
        {
            get => finalIntensityProjection;
            set
            {
                finalIntensityProjection  = value;
                _UpdateInstancedProperties(true);
            }
        }
        public float FinalIntensityFixture
        {
            get => finalIntensityFixture;
            set
            {
                finalIntensityFixture  = value;
                _UpdateInstancedProperties(true);
            }
        }
        public int SelectGOBO
        {
            get => selectGOBO;
            set
            {
                selectGOBO = value;
                _UpdateInstancedProperties(true);
            }
        }
        public bool EnableAudioLink
        {
            get => enableAudioLink;
            set
            {
                enableAudioLink = value;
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
        public Vector2 TextureSamplingCoordinates
        {
            get => textureSamplingCoordinates;
            set
            {
                textureSamplingCoordinates = value;
                _UpdateInstancedProperties(true);
            }
        }
        // public bool InvertPan
        // {
        //     get => invertPan;
        //     set
        //     {
        //         invertPan = value;
        //         _UpdateInstancedProperties();
        //     }
        // }
        // public bool InvertTilt
        // {
        //     get => invertTilt;
        //     set
        //     {
        //         invertTilt = value;
        //         _UpdateInstancedProperties();
        //     }
        // }
        public float SpinSpeed
        {
            get => spinSpeed;
            set
            {
                spinSpeed = value;
                _UpdateInstancedProperties(true);
            }
        }
        public bool ProjectionSpin
        {
            get => enableAutoSpin;
            set
            {
                enableAutoSpin = value;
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
        // public float Pan
        // {
        //     get => panOffsetBlueGreen;
        //     set
        //     {
        //         panOffsetBlueGreen = value;
        //         _UpdateInstancedProperties(true);
        //     }
        // }
        // public float Tilt
        // {
        //     get => tiltOffsetBlue;
        //     set
        //     {
        //         tiltOffsetBlue = value;
        //         _UpdateInstancedProperties(true);
        //     }
        
        #endregion

        private MaterialPropertyBlock _SetFinalIntensityComponents(MaterialPropertyBlock props, MeshRenderer meshRenderer)
        {
            if (!finalIntensityComponentMode) return props;
            if (meshRenderer.gameObject.name.ToLower().Contains("volume") || 
               meshRenderer.gameObject.name.ToLower().Contains("flare"))
            {
                props.SetFloat("_FinalIntensity", finalIntensityVolumetric);
            }
            else if (meshRenderer.gameObject.name.ToLower().Contains("project"))
            {
                props.SetFloat("_FinalIntensity", finalIntensityProjection);
            }
            else
            {
                props.SetFloat("_FinalIntensity", finalIntensityFixture);
            }
            
            return props;
        }
        
        public void _UpdateInstancedProperties(bool isAudioLinkActive)
        {   
            if (objRenderers == null || objRenderers.Length == 0)
            {
                Debug.LogError("Please add at least one fixture renderer.");
                return;
            }
            
            _SetProps();
            
            //Color Texture Sampling
            _props.SetFloat("_TextureColorSampleX", textureSamplingCoordinates.x);
            _props.SetFloat("_TextureColorSampleY", textureSamplingCoordinates.y);
            _props.SetInt("_EnableColorTextureSample", enableColorTextureSampling ? 1 : 0);
            _props.SetInt("_UseTraditionalSampling", traditionalColorTextureSampling ? 1 : 0);
            _props.SetInt("_EnableThemeColorSampling", enableThemeColorSampling ? 1 : 0);
            _props.SetInt("_ThemeColorTarget", themeColorTarget);

            //AudioLink Stuff
            _props.SetFloat("_EnableAudioLink", isAudioLinkActive ? (enableAudioLink ? 1f : 0f) : 0f);
            _props.SetInt("_EnableColorChord", isAudioLinkActive ? (enableColorChord ? 1 : 0) : 0);
            //props.SetFloat("_NumBands", spectrumBands.Length);
            _props.SetFloat("_Delay", delay);
            _props.SetFloat("_BandMultiplier", bandMultiplier);
            _props.SetFloat("_Band", 1.0f * (int)band);
            //Movement Stuff
            // props.SetInt("_PanInvert", invertPan ? 1 : 0);
            // props.SetInt("_TiltInvert", invertTilt ? 1 : 0);
            _props.SetInt("_EnableSpin", enableAutoSpin ? 1 : 0);
            _props.SetFloat("_SpinSpeed", spinSpeed);
            // props.SetFloat("_FixtureRotationX", tiltOffsetBlue);
            // props.SetFloat("_FixtureBaseRotationY", panOffsetBlueGreen);
            //Other Stuff
            _props.SetInt("_ProjectionSelection", selectGOBO);
            _props.SetColor("_Emission", lightColorTint);
            _props.SetFloat("_ConeWidth", coneWidth);
            _props.SetFloat("_GlobalIntensity", globalIntensity);
            _props.SetFloat("_FinalIntensity", finalIntensity);
            _props.SetFloat("_ConeLength", Mathf.Abs(coneLength - 10.0f));
            _props.SetFloat("_MaxConeLength", maxConeLength);
            
            foreach (var meshRenderer in objRenderers)
            {
                if (meshRenderer != null)
                {
                    meshRenderer.SetPropertyBlock(_SetFinalIntensityComponents(_props, meshRenderer));
                }
            }
        }
        
        private void Init(bool withAudioLink)
        {
            if (objRenderers == null || objRenderers.Length == 0)
            {
                Debug.Log("Please add at least one fixture renderer.");
                //enableInstancing = false;
                return;
            }
        
            _SetProps();
            _UpdateInstancedProperties(withAudioLink);
        }
        
        //EDITOR STUFF
#if !COMPILER_UDONSHARP && UNITY_EDITOR
        private void SetConstraints(VRStageLighting_AudioLink_Static fixture)
        {
            ConstraintSource source = new ConstraintSource();
            
            source.sourceTransform = fixture.targetToFollow;
            source.weight = 1.0f;
            
            if (fixture.targetConstraint.sourceCount <= 0)
            {
                fixture.targetConstraint.AddSource(source);
            }
            else
            {
                fixture.targetConstraint.SetSource(0,source);
            }
            //Debug.Log(fixture.name + " is set to follow " + fixture.targetConstraint.GetSource(0).sourceTransform.name);
        }
        
        public void _CheckConstraints(VRStageLighting_AudioLink_Static fixture)
        {
            if (fixture.targetToFollow == null) return;
            
            if (fixture.targetConstraint == null)
            {
                //Debug.Log("Couldn't Find Target Constraint... Attempting To grab it");
                bool hasConstraint = false;
                AimConstraint[] constraints = fixture.GetComponentsInChildren<AimConstraint>();
                foreach(var constraint in constraints)
                {
                    if (constraint.gameObject.name.Contains("Head"))
                    {
                        fixture.targetConstraint = constraint;
                        hasConstraint = true;
                        break;
                    }
                }
                if (!hasConstraint)
                {
                    Debug.Log("This fixture does not support target following/tracking");
                    fixture.targetToFollow = null;
                }
                else
                {
                    SetConstraints(fixture);
                }
            }
            else
            {
                //Debug.Log("Found Target Constraint " + fixture.targetConstraint.name + ". Attempting to update source...");
                if(fixture.targetConstraint.sourceCount > 0)
                {
                    //Debug.Log("Constraint already has source... Updating it...");
                    if(fixture.targetConstraint.GetSource(0).sourceTransform != fixture.targetToFollow)
                    {
                        SetConstraints(fixture);
                    }
                }
                else
                {
                    //Debug.Log("Constraint does not have a source... Updating it...");
                    SetConstraints(fixture);
                }
            }
        }
        
        private void OnDrawGizmos()
        {
#if UDONSHARP
            #pragma warning disable 0618 //suppressing obsoletion warnings
            this.UpdateProxy(ProxySerializationPolicy.RootOnly);
            #pragma warning restore 0618 //suppressing obsoletion warnings
#endif
            Gizmos.color = lightColorTint;
            if(targetToFollow != null)
            {
                Gizmos.DrawWireSphere(targetToFollow.position, 0.25f);
            }
            Gizmos.DrawWireSphere(transform.position, 0.05f);
        }
        
        //Handle Duplication Events
        void OnValidate()
        {
            Event e = Event.current;
    
            if (e != null)
            {
                if (e.type == EventType.ExecuteCommand && e.commandName == "Duplicate")
                {
                    Init(false);
                    return;
                }
            }
        }
        #endif
    }
}
