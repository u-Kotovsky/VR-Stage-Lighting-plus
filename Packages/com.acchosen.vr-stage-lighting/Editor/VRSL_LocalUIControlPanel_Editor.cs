using System.Linq;
using UnityEngine;

#if UNITY_EDITOR && !COMPILER_UDONSHARP
using System;
using UnityEditor;
using System.Collections.Generic;

#if UDONSHARP
using UdonSharpEditor;
#endif
#endif
 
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

        private bool _defaultInspectorFolded;
        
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
                _GetNewMaterials(controlPanel);
            }
            if (GUILayout.Button(new GUIContent("Remove Empty Materials",
                    "Removes all Empty Material slots from material lists.")))
            {
                _RemoveEmptyMaterials();
            }
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.Space();

            if (GUILayout.Button("Generate Parameters Map"))
            {
                GenerateParameterMap();
            }
            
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
                        GenerateParameterMap();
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

        private static void GenerateParameterMap()
        {
            FixtureTextureBaker.BakeTexture(FixtureTextureBaker.targetAssetPath, 
                FixtureTextureBaker.GetAllFixturesInScene()
#if VRSL_GPUREADBACK
                , FixtureTextureBaker.GetAllGpuReadbacksInScene()
#endif
            );
            FixtureTextureBaker.ReplaceParameterMapTextureInCurrentScene(FixtureTextureBaker.targetAssetPath);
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

        public void _GetNewMaterials(VRSL_LocalUIControlPanel panel)
        {
            var sceneObjects = GetAllObjectsOnlyInScene();
            var freshFixtureMats = new List<Material>(panel.fixtureMaterials);
            var freshVolumetricMats = new List<Material>(panel.volumetricMaterials);
            var freshProjectionMats = new List<Material>(panel.projectionMaterials);
            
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

            panel.fixtureMaterials = freshFixtureMats.ToArray();
            panel.volumetricMaterials = freshVolumetricMats.ToArray();
            panel.projectionMaterials = freshProjectionMats.ToArray();
            
            if (PrefabUtility.IsPartOfAnyPrefab(this))
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(this);
            }
        }
#endif
    }
}
#endif