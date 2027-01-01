#if !COMPILER_UDONSHARP && UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VRSL.EditorScripts
{
    public static class TextureSlicer
    {
        public static void CreateSlice(string pathToAssets, string prefix, RenderTexture sourceTex, Rect rect, float angle)
        {
            if (!Directory.Exists(pathToAssets))
            {
                throw new DirectoryNotFoundException(pathToAssets);
            }
            
            var activeScene = SceneManager.GetActiveScene();

            // todo: find an appropriate way to limit max width/height here
            if (sourceTex.width < 1 /*|| sourceTex.width > 4096*/)
            {
                throw new ArgumentOutOfRangeException(nameof(sourceTex.width), sourceTex.width, $"{nameof(sourceTex)}.{sourceTex.width} is out of range.");
            }

            // todo: find an appropriate way to limit max width/height here
            if (sourceTex.height < 1 /*|| sourceTex.height > 4096*/)
            {
                throw new ArgumentOutOfRangeException(nameof(sourceTex.height), sourceTex.height, $"{nameof(sourceTex)}.{sourceTex.height} is out of range.");
            }
            
            Vector2 sourceSize = new Vector2(sourceTex.width, sourceTex.height);
            
            // Create a rendering material
            var material = new Material(Shader.Find("VRSL/Slice"));
            material.name = $"{prefix}-Mat-{activeScene.name}-{sourceTex.name}";
            material.SetTexture("_MainTex", sourceTex);
            material.SetVector("_RectOffset", rect.position);
            material.SetVector("_RectSize", rect.size);
            material.SetVector("_SourceSize", sourceSize);
            material.SetFloat("_Rotation", angle);
            
            // Create a rendering CRT
            var crt = new CustomRenderTexture((int)rect.width, (int)rect.height);
            crt.name = $"{prefix}-CRT-{activeScene.name}-{sourceTex.name}";
            crt.material = material;

            // Create a simple view material of the CRT
            var viewMaterial = new Material(Shader.Find("Unlit/Texture"));
            viewMaterial.name = $"{prefix}-View-{activeScene.name}-{sourceTex.name}";
            viewMaterial.SetTexture("_MainTex", crt);
            
            // Save the assets
            AssetDatabase.CreateAsset(material, $"{pathToAssets}/{material.name}.asset");
            AssetDatabase.CreateAsset(crt, $"{pathToAssets}/{crt.name}.asset");
            AssetDatabase.CreateAsset(viewMaterial, $"{pathToAssets}/{viewMaterial.name}.asset");
            
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        [MenuItem("Assets/Create/VRSL/Create Slice Texture")]
        public static void CreateSliceUI()
        {
            var target = Selection.activeObject;

            if (target is RenderTexture rt)
            {
                var path = EditorUtility.SaveFilePanelInProject("Slice", "Slice", "", "Slice");

                const string separator = "/";
                string prefix = path.Split(separator).Last();
                    
                // normalize path
                path = path.Replace("\\", separator);
                path = string.Join(separator, path.Split(separator).SkipLast(1));
                //path = path.Replace("Assets" + separator, "");
                //path = Application.dataPath + separator + path;

                try
                {
                    CreateSlice(path, prefix, rt, new Rect(0, 0, rt.width, rt.height), 0);
                }
                catch (DirectoryNotFoundException e)
                {
                    EditorUtility.DisplayDialog("Error", $"Directory '{path}' was not found!", "OK");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    throw;
                }
            }
            else
            {
                EditorUtility.DisplayDialog("Error", "Please select a RenderTexture", "OK");
            }
        }
    }
}
#endif