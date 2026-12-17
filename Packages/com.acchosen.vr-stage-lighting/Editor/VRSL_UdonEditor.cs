using System.Collections;
using UnityEngine;

#if UNITY_EDITOR && !COMPILER_UDONSHARP
using UnityEditor;
#endif

#if UNITY_EDITOR && !COMPILER_UDONSHARP
namespace VRSL.EditorScripts
{
    [CanEditMultipleObjects]
    public class VRSL_UdonEditor : Editor
    {
        private const string DisplayVersionText = "VR Stage Lighting: <b><color=white>{0}</color></b>"; // 6a15ce is hard for eye to read.
        private const string PackagePath = "Packages/com.acchosen.vr-stage-lighting/package.json";
        private readonly Package _package = VRSLPackageUtility.ReadPackage(PackagePath);
        
        public string Version { get => _package.version; }

        protected void DrawCenteredInfo()
        {
            VRSLStyles.ShurikenHeaderCentered($"UnityEditor: {Application.unityVersion}, {DisplayVersionText.Replace("{0}", _package.version)}");
        }
        
        public static BitArray GetBitArray(int size, bool value = false)
        {
            var bitArray = new BitArray(new bool[size]);

            for (var i = 0; i < bitArray.Count; i++)
            {
                bitArray[i] = value;
            }

            return bitArray;
        }
    }
}
#endif