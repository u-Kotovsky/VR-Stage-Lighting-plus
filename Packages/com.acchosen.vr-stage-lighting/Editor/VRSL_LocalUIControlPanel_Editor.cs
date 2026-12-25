using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
#if UDONSHARP
using UdonSharp;
using VRC.SDKBase;
using VRC.Udon;
using static VRC.SDKBase.VRCShader;
#else
using static UnityEngine.Shader;
using UnityEngine.Rendering;
#endif

#if UNITY_EDITOR && !COMPILER_UDONSHARP
using System;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

#if UDONSHARP
using UdonSharpEditor;
#endif
#endif

using VRSL;
 
#if !COMPILER_UDONSHARP && UNITY_EDITOR
namespace VRSL.EditorScripts
{
    [CustomEditor(typeof(VRSL_LocalUIControlPanel))]
    public class VRSL_LocalUIControlPanel_Editor : VRSL_UdonEditor
    {
        private SerializedProperty 
            audioLinkLasers, audiolinkLights, dmxLights, 
            isUsingDMX,isUsingAudioLink, 
            fixtureDefGUID, 
            volumetricMeshQuality;

        private bool _defaultInspectorFolded = false;
        
        public void OnEnable() 
        {
            audioLinkLasers = serializedObject.FindProperty("audioLinkLasers");
            audiolinkLights = serializedObject.FindProperty("audiolinkLights");
            dmxLights = serializedObject.FindProperty("dmxLights");
            isUsingDMX = serializedObject.FindProperty("isUsingDMX");
            isUsingAudioLink = serializedObject.FindProperty("isUsingAudioLink");
            fixtureDefGUID = serializedObject.FindProperty("fixtureDefGUID");
            volumetricMeshQuality = serializedObject.FindProperty("volumetricMeshQuality");

            // Write version of VRSL to the control panel text element.
            var t = (VRSL_LocalUIControlPanel)target;
            t.versionTextPro.text = $"v{Version}";
            serializedObject.ApplyModifiedProperties();
        }
        
        public void _RemoveEmptyMaterials()
        {
            var controlPanel = (VRSL_LocalUIControlPanel)target;
            var count = controlPanel.fixtureMaterials.Count(t => t == null);

            var newArray = new Material[controlPanel.fixtureMaterials.Length - count];
            var otherCount = 0;
            foreach (var material in controlPanel.fixtureMaterials)
            {
                if (material == null) continue;
                newArray[otherCount] = material;
                otherCount++;
            }
            controlPanel.fixtureMaterials = newArray;
        }
        
        public override void OnInspectorGUI()
        {
#if UDONSHARP
            if (UdonSharpGUI.DrawDefaultUdonSharpBehaviourHeader(target)) return;
#endif
            EditorGUI.BeginChangeCheck();
            serializedObject.Update();
            DrawCenteredInfo();
            
            EditorGUILayout.Space();
            
            VRSL_LocalUIControlPanel controlPanel = (VRSL_LocalUIControlPanel)target;

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button(new GUIContent("Force Update AudioLink Sample Texture",
                    "Updates all AudioLink VRSL Fixtures to sample from the selected target texture when texture sampling is enabled on the fixture.")))
            {
                controlPanel._ForceUpdateVideoSampleTexture();
            }
            if (GUILayout.Button(new GUIContent("Apply Quality Modes to All Materials",
                    "Applies currently set quality modes to all materials.")))
            {
                controlPanel._UpdateAllQualityModes();
            }
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.Space();
            
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button(new GUIContent("Search For VRSL Materials",
                    "Adds VRSL Compatible Materials in scene to materials lists")))
            {
                controlPanel._GetNewMaterials();
            }
            if (GUILayout.Button(new GUIContent("Remove Empty Materials",
                    "Removes all Empty Material slots from material lists.")))
            {
                _RemoveEmptyMaterials();
            }
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.Space();
            
            if (isUsingDMX.boolValue)
            {
                for (int i = 0; i < dmxLights.arraySize; i++)
                {
                    EditorGUILayout.PropertyField(dmxLights.GetArrayElementAtIndex(i));
                }
            }
            if (isUsingAudioLink.boolValue)
            {
                for (int i = 0; i < dmxLights.arraySize; i++)
                {
                    EditorGUILayout.PropertyField(audiolinkLights.GetArrayElementAtIndex(i));
                    EditorGUILayout.PropertyField(audioLinkLasers.GetArrayElementAtIndex(i));
                }
            }
            EditorGUILayout.LabelField($"Fixture Definition GUID (legacy): {fixtureDefGUID.stringValue}");
            EditorGUILayout.LabelField($"Volumetric Mesh Quality State: {volumetricMeshQuality.intValue}");
            
            EditorGUILayout.LabelField($"Fixture infos: {FixtureManager.GetInstance().Fixtures.Count}");
            
            DisplaySetupInformation(controlPanel);

            #region Default inspector
            _defaultInspectorFolded = EditorGUILayout.Foldout(_defaultInspectorFolded, "Default Inspector");
            if (_defaultInspectorFolded)
            {
                base.OnInspectorGUI();
            }
            #endregion

            if (EditorGUI.EndChangeCheck())
            {
                //Debug.Log("Found changes");
                serializedObject.ApplyModifiedProperties();
                Repaint();
            }
        }

        private bool _setupInformationFolded = true;
        private int _setupProblemCount;

        private void DisplaySetupInformation(VRSL_LocalUIControlPanel panel)
        {
            _setupInformationFolded = EditorGUILayout.BeginFoldoutHeaderGroup(_setupInformationFolded, "Setup Information");

            if (_setupInformationFolded)
            {
                _setupProblemCount = 0;
                
                // check if stuff assigned
                // todo: add easy fix buttons if one is available
                // TODO: some of them are DMX or AudioLink related only
                if (panel.dmxParametersMap == null)
                {
                    AddHelpBox($"{nameof(panel.dmxParametersMap)} is not assigned!", MessageType.Error, true, () =>
                    {
                        // todo: if we have ParameterMap texture in unity project, find it and reference it.
                        // todo: if we dont, opt in for baking
                        // todo: or just bake and assign
                        Debug.Log($"Auto fix for '{nameof(panel.dmxParametersMap)}' is in progress!");
                        FixtureTextureBaker.BakeTexture(FixtureTextureBaker.targetAssetPath, 
                            FixtureTextureBaker.GetAllFixturesInScene()
                            #if VRSL_GPUREADBACK
                            , FixtureTextureBaker.GetAllGpuReadbacksInScene()
                            #endif
                            );
                        FixtureTextureBaker.ReplaceParameterMapTextureInCurrentScene(FixtureTextureBaker.targetAssetPath);
                    });
                    _setupProblemCount++;
                }

                if (panel.videoSampleTargetTexture == null)
                {
                    AddHelpBox($"{nameof(panel.videoSampleTargetTexture)} is not assigned!", MessageType.Error, false, // todo: we do not have any fixes for this yet. do it manually
                        () =>
                        {
                            // todo: if it uses VideoTXL, try to find target texture
                            // todo: if not, do not let user have autofix enabled lol
                            Debug.Log($"Auto fix for '{nameof(panel.videoSampleTargetTexture)}' is in progress!");
                        });
                    _setupProblemCount++;
                }

                if (_setupProblemCount == 0)
                {
                    EditorGUILayout.LabelField($"No problems found");
                }
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
        }

        private void AddHelpBox(string message, MessageType messageType = MessageType.Info, bool autoFix = false, Action autoFixCallback = null)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.HelpBox(message, messageType);
            GUI.enabled = autoFix;
            if (GUILayout.Button("Auto Fix", GUILayout.MaxWidth(65), GUILayout.MaxHeight(38)))
            {
                autoFixCallback?.Invoke();
            }
            GUI.enabled = true;
            EditorGUILayout.EndHorizontal();
        }
    }
}
#endif