#if UNITY_EDITOR && !COMPILER_UDONSHARP
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

using VRSL;

namespace VRSL.EditorScripts
{
    // ensure class initializer is called whenever scripts recompile
    [InitializeOnLoad]
    public static class PlayModeStateChanged
    {
        // register an event handler when the class is initialized
        static PlayModeStateChanged()
        {
            EditorApplication.playModeStateChanged += LogPlayModeState;
            UnityEditor.SceneManagement.EditorSceneManager.sceneOpened += OnEditorSceneManagerSceneOpened;
            EditorApplication.update += RunOnce;
            //LoadFixtureSettings();
        }

        private static void RunOnce()
        {
            LoadFixtureSettings();
            //Debug.Log("Running Once... " + EditorApplication.update);
            EditorApplication.update -= RunOnce;
        }

        private static void OnEditorSceneManagerSceneOpened(Scene scene, UnityEditor.SceneManagement.OpenSceneMode mode)
        {
            //Debug.LogFormat("SceneOpened: {0}", scene.name);
            LoadFixtureSettings();
        }

        private static void LogPlayModeState(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredEditMode)
            {
                LoadFixtureSettings();
            }
        }

        [RuntimeInitializeOnLoadMethod]
        private static void LoadFixtureSettings()
        {
            var audioLinkLights = Object.FindObjectsOfType<VRStageLighting_AudioLink_Static>();
            var dmxLights = Object.FindObjectsOfType<VRStageLighting_DMX_Static>();
            var audioLinkLasers = Object.FindObjectsOfType<VRStageLighting_AudioLink_Laser>();
            var controlPanels = Object.FindObjectsOfType<VRSL_LocalUIControlPanel>();
            
            foreach (VRStageLighting_DMX_Static fixture in dmxLights)
            {
                fixture._UpdateInstancedProperties(Application.isPlaying);
            }

            foreach(VRStageLighting_AudioLink_Laser fixture in audioLinkLasers)
            {
                fixture._UpdateInstancedProperties(Application.isPlaying);
            }

            foreach(VRStageLighting_AudioLink_Static fixture in audioLinkLights)
            {
                fixture._UpdateInstancedProperties(Application.isPlaying);
            }

            foreach(VRSL_LocalUIControlPanel panel in controlPanels)
            {
                panel._CheckDepthLightStatus();
            }
        }
    }
}

#endif