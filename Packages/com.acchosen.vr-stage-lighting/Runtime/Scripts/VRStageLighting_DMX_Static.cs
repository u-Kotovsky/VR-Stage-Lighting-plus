using System;
using UnityEngine;

#if UDONSHARP
using UdonSharp;
#endif

namespace VRSL
{
#if UDONSHARP
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
#endif
    public class VRStageLighting_DMX_Static :
#if UDONSHARP
        UdonSharpBehaviour
#else
        MonoBehaviour
#endif
    {
        private string Prefix = nameof(VRStageLighting_DMX_Static);

        private string GetPrefix(string methodName)
        {
            return $"[{Prefix}:{methodName}]";
        }
        
        #region DMX Settings
        public bool enableDMXChannels = true;
        public bool IsDMX
        {
            get => enableDMXChannels;
            set
            {
                enableDMXChannels = value;
                _UpdateInstancedProperties(true);
            }
        }
        
        public int fixtureID;
        public int dmxChannel = 1;
        public int dmxUniverse = 1;
        
        private int calculatedDMXChannel;
        public int _GetDMXChannel()
        {
            return calculatedDMXChannel;
        }
        
        private int calculatedDMXUniverse;
        public int _GetUniverse()
        {
            return calculatedDMXUniverse;
        }

        [HideInInspector]
        public int globalChannelIndex;
        public int GlobalChannelIndex
        {
            get
            {
                SetGlobalChannelFromLocal();
                return globalChannelIndex;
            }
            set
            {
                globalChannelIndex = Math.Abs(value);
                SetLocalChannelFromGlobal();
            }
        }
        
        public bool enableDmxTranslate;
        public int dmxTranslateChannel;
        
        [Range(0.0f, 12.0f)]
        public int Channel;
        #endregion
        
        #region General Settings
        [Range(0,1)]
        public float globalIntensity = 1;
        public float GlobalIntensity
        {
            get => globalIntensity;
            set
            {
                globalIntensity = value;
                _UpdateInstancedProperties(true);
            }
        }
        
        [Range(0,1)]
        public float finalIntensity = 1;
        public float FinalIntensity
        {
            get => finalIntensity;
            set
            {
                finalIntensity = value;
                _UpdateInstancedProperties(true);
            }
        }
        
        public bool finalIntensityComponentMode;
        public bool FinalIntensityComponentMode
        {
            get => finalIntensityComponentMode;
            set
            {
                finalIntensityComponentMode = value;
                _UpdateInstancedProperties(true);
            }            
        }
        
        [Range(0,1)]
        public float finalIntensityVolumetric = 1;
        public float FinalIntensityVolumetric
        {
            get => finalIntensityVolumetric;
            set
            {
                finalIntensityVolumetric = value;
                _UpdateInstancedProperties(true);
            }
        }
        
        [Range(0,1)]
        public float finalIntensityProjection = 1;
        public float FinalIntensityProjection
        {
            get => finalIntensityProjection;
            set
            {
                finalIntensityProjection  = value;
                _UpdateInstancedProperties(true);
            }
        }
        
        [Range(0,1)]
        public float finalIntensityFixture = 1;
        public float FinalIntensityFixture
        {
            get => finalIntensityFixture;
            set
            {
                finalIntensityFixture  = value;
                _UpdateInstancedProperties(true);
            }
        }
        
        [ColorUsage(false,true)]
        public Color lightColorTint = Color.white * 2.0f;
        public Color LightColorTint
        {
            get => lightColorTint;
            set
            {
                lightColorTint = value;
                _UpdateInstancedProperties(true);
            }
        }
        #endregion
        
        #region Movement Settings
        public bool invertPan;
        public bool InvertPan
        {
            get => invertPan;
            set
            {
                invertPan = value;
                _UpdateInstancedProperties(true);
            }
        }
        
        public bool invertTilt;
        public bool InvertTilt
        {
            get => invertTilt;
            set
            {
                invertTilt = value;
                _UpdateInstancedProperties(true);
            }
        }
        
        public bool isUpsideDown;
        #endregion
        
        #region Fixture Settings
        public bool enableAutoSpin = true;
        public bool ProjectionSpin
        {
            get => enableAutoSpin;
            set
            {
                enableAutoSpin = value;
                _UpdateInstancedProperties(true);
            }
        }
        
        public bool enableStrobe = true;
        
        [Range(0,360.0f)]
        public float tiltOffsetBlue = 90.0f;
        public float Tilt
        {
            get => tiltOffsetBlue;
            set
            {
                tiltOffsetBlue = value;
                _UpdateInstancedProperties(true);
            }
        }

        [Range(0,360.0f)]
        public float panOffsetBlueGreen;
        public float Pan
        {
            get => panOffsetBlueGreen;
            set
            {
                panOffsetBlueGreen = value;
                _UpdateInstancedProperties(true);
            }
        }
        
        [Range(1,8)]
        public int selectGOBO = 1;
        public int SelectGOBO
        {
            get => selectGOBO;
            set
            {
                selectGOBO = value;
                _UpdateInstancedProperties(true);
            }
        }
        
        [NonReorderable]
        public MeshRenderer[] objRenderers;

        [Range(0, 5.5f)]
        public float coneWidth = 2.5f;
        public float ConeWidth
        {
            get => coneWidth;
            set
            {
                coneWidth = value;
                _UpdateInstancedProperties(true);
            }
        }

        [Range(0.5f, 10.0f)]
        public float coneLength = 8.5f;
        public float ConeLength
        {
            get => ConeLength;
            set
            {
                coneLength = value;
                _UpdateInstancedProperties(true);
            }
        }
        
        [Range(0.275f,10.0f)]
        public float maxConeLength = 1.0f;
        public float MaxConeLength
        {
            get => MaxConeLength;
            set
            {
                maxConeLength = value;
                _UpdateInstancedProperties(true);
            }
        }

        public float maxMinPan = 180f;
        public float maxMinTilt = -180f;

        [HideInInspector]
        public int fixtureDefintion;

        public string fixtureInfoGuid; // points to a asset guid that has info for this fixture.
        #endregion

        #region DMX512 Helpers
        private void SetGlobalChannelFromLocal()
        {
            //globalChannelIndex = dmxChannel - 1 + ((dmxUniverse - 1) * 512);
            globalChannelIndex = GetGlobalChannel(dmxUniverse, dmxChannel);
        }
        
        private void SetLocalChannelFromGlobal()
        {
            GetUniverseAndChannel(globalChannelIndex, out dmxUniverse, out dmxChannel);
            
            calculatedDMXChannel = dmxChannel;
            calculatedDMXUniverse = dmxUniverse;
        }

        /// <summary>
        /// Get global channel index based on universe and channel
        /// </summary>
        /// <param name="universe"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public int GetGlobalChannel(int universe, int channel)
        {
            return channel - 1 + ((universe - 1) * 512);
        }

        /// <summary>
        /// Get universe and channel based on global channel index
        /// </summary>
        /// <param name="globalChannelIndex"></param>
        /// <param name="universe"></param>
        /// <param name="channel"></param>
        public void GetUniverseAndChannel(int globalChannelIndex, out int universe, out int channel)
        {
            var offset = globalChannelIndex + 1;
            universe = (offset / 512) + 1;
            channel = offset % 512;
        }
        #endregion

        private MaterialPropertyBlock _props;
        
        [HideInInspector]
        public bool foldout;

        private void Start() => Init(true);

        private void Init(bool withDmx) => _UpdateInstancedProperties(withDmx);

        /// <summary>
        /// Returns GlobalChannelIndex, from dmxUniverse.dmxChannel
        /// </summary>
        /// <returns></returns>
        private int RawDmxConversion()
        {
            calculatedDMXChannel = dmxChannel;
            calculatedDMXUniverse = dmxUniverse;
            return Mathf.Abs(dmxChannel + ((dmxUniverse - 1) * 512)) - 1;
        }

        private MaterialPropertyBlock _SetFinalIntensityComponents(MaterialPropertyBlock props, MeshRenderer meshRenderer)
        {
            if (!finalIntensityComponentMode) return props;
            
            var objNameLower = meshRenderer.gameObject.name.ToLower();
            if (objNameLower.Contains("volume") || 
                objNameLower.Contains("flare"))
            {
                props.SetFloat("_FinalIntensity", finalIntensityVolumetric);
            }
            else if(objNameLower.Contains("project"))
            {
                props.SetFloat("_FinalIntensity", finalIntensityProjection);
            }
            else
            {
                props.SetFloat("_FinalIntensity", finalIntensityFixture);
            }
            
            return props;
        }
        
        /// <summary>
        /// Initialize instanced properties as active fixture
        /// </summary>
        public void _UpdateInstancedProperties(bool isActive)
        {
            if (objRenderers == null || objRenderers.Length <= 0)
            {
                Debug.LogError(string.Format("{0} ({1}:{2}) There are no object renderers on {3}.",
                    GetPrefix(nameof(_UpdateInstancedProperties)), nameof(isActive), isActive, gameObject.name));
                return;
            }
            
            _props = new MaterialPropertyBlock();

            _props.SetInt("_EnableDMX", isActive && enableDMXChannels ? 1 : 0);
            _props.SetInt("_DMXChannel", RawDmxConversion());
            _props.SetInt("_EnableDMXTranslateChannel", isActive && enableDmxTranslate ? 1 : 0);
            _props.SetInt("_DMXTranslateChannel", dmxTranslateChannel);
            _props.SetInt("_PanInvert", invertPan ? 1 : 0);
            _props.SetInt("_TiltInvert", invertTilt ? 1 : 0);
            _props.SetInt("_EnableStrobe", isActive && enableStrobe ? 1 : 0);
            _props.SetInt("_EnableSpin", enableAutoSpin ? 1 : 0);
            _props.SetInt("_ProjectionSelection", selectGOBO);
            _props.SetFloat("_FixtureRotationX", tiltOffsetBlue);
            _props.SetFloat("_FixtureBaseRotationY", panOffsetBlueGreen);
            _props.SetColor("_Emission", lightColorTint);
            _props.SetColor("_EmissionDMX", lightColorTint);
            _props.SetFloat("_ConeWidth", coneWidth);
            _props.SetFloat("_GlobalIntensity", globalIntensity);
            _props.SetFloat("_FinalIntensity", finalIntensity);
            _props.SetFloat("_ConeLength", Mathf.Abs(coneLength - 10.5f));
            _props.SetFloat("_MaxConeLength", maxConeLength);
            _props.SetFloat("_MaxMinPanAngle", maxMinPan/2.0f);
            _props.SetFloat("_MaxMinTiltAngle", maxMinTilt/2.0f);
            
            foreach (var meshRenderer in objRenderers)
            {
                ApplyPropertyBlockWithFinalIntensity(meshRenderer, _props);
            }
        }

        private void ApplyPropertyBlockWithFinalIntensity(MeshRenderer component, MaterialPropertyBlock propertyBlock)
        {
            if (component)
            {
                component.SetPropertyBlock(_SetFinalIntensityComponents(propertyBlock, component));
            }
        }

#if UNITY_EDITOR && !COMPILER_UDONSHARP
        private void OnValidate()
        {
            var e = Event.current;

            if (e == null) return;
            if (e.type == EventType.ExecuteCommand && e.commandName == "Duplicate")
            {
                Init(false);
            }
        }
#endif
    }
}