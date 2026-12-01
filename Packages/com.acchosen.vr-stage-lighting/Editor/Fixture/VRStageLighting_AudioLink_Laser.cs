#if !COMPILER_UDONSHARP && UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;
#if UDONSHARP
using UdonSharpEditor;
#endif

namespace VRSL.EditorScripts
{
    [CustomEditor(typeof(VRStageLighting_AudioLink_Laser))]
    [CanEditMultipleObjects]
    public class VRStageLighting_AudioLink_Laser_Editor : VRSL_UdonEditor
    {
        private void OnEnable()
        {
            EditorApplication.hierarchyChanged += HierarchyChanged;
        }
    
        private void OnDisable()
        {
            EditorApplication.hierarchyChanged -= HierarchyChanged;
        }

        private void HierarchyChanged()
        {
            var fixture = (VRStageLighting_AudioLink_Laser)target;
            UpdateSettings(fixture);
        }
        
        private void UpdateSettings(VRStageLighting_AudioLink_Laser fixture)
        {
            if (fixture.objRenderers.Length <= 0) return;
            if (fixture.objRenderers.Any(rend => rend == null)) return;
            
            fixture._UpdateInstancedProperties(Application.isPlaying);
        }

        public override void OnInspectorGUI()
        {
#if UDONSHARP
            if (UdonSharpGUI.DrawDefaultUdonSharpBehaviourHeader(target)) return;
#endif
            DrawCenteredInfo();
            
            var fixture = (VRStageLighting_AudioLink_Laser)target;
            
            EditorGUI.BeginChangeCheck();
            
            base.OnInspectorGUI();
            
            // todo: custom inspector
            
            if (EditorGUI.EndChangeCheck())
            {
                foreach(var obj in targets)
                {
                    var targetFixture = (VRStageLighting_AudioLink_Laser)obj;
                    UpdateSettings(targetFixture);
                }
            }
        }
    }
}
#endif