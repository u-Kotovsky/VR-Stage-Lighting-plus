using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

#if UDONSHARP
using UdonSharp;
using VRC.SDKBase;
using VRC.Udon;
#endif

#if UDONSHARP
[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
#endif
public class VRSL_AudioLink_SmoothingPanel : 
#if UDONSHARP
    UdonSharpBehaviour
#else
    MonoBehaviour
#endif
{
    public Material smoothingMaterial;
    public Slider bassSmoothingSlider, lowerMidSmoothingSlider, upperMidSmoothingSlider, trebleSmoothingSlider, colorChordSmoothingSlider;
    public Text bassSmoothingText, lowerMidSmoothingText, upperMidSmoothingText, trebleSmoothingText, colorChordSmoothingText;
    private float bassSmoothingInit, lowerMidSmoothingInit, upperMidSmoothingInit, trebleSmoothingInit, colorChordSmoothingInit;
    public CustomRenderTexture smoothingTexture;
    public Camera audioLinkCamera;

    private void Start() 
    {
        if (smoothingTexture && audioLinkCamera)
        {
            audioLinkCamera.targetTexture = smoothingTexture;
        }
        else
        {
            Debug.LogError("AudioLink Camera not found! Please add a reference to the AudioLink camera to the AudioLink Smoothing Panel Script!");
        }
        
        bassSmoothingInit = bassSmoothingSlider.value;
        lowerMidSmoothingInit = lowerMidSmoothingSlider.value;
        upperMidSmoothingInit = upperMidSmoothingSlider.value;
        trebleSmoothingInit = trebleSmoothingSlider.value;
        colorChordSmoothingInit = colorChordSmoothingSlider.value;
        
        UpdateSettings();
    }

    private void UpdateText()
    {
        bassSmoothingText.text = FloatToString(bassSmoothingSlider.value);
        lowerMidSmoothingText.text = FloatToString(lowerMidSmoothingSlider.value);
        upperMidSmoothingText.text = FloatToString(upperMidSmoothingSlider.value);
        trebleSmoothingText.text = FloatToString(trebleSmoothingSlider.value);
        colorChordSmoothingText.text = FloatToString(colorChordSmoothingSlider.value);
    }

    private string FloatToString(float value)
    {
        return  (Mathf.Abs(value - 1f)*100f).ToString(CultureInfo.InvariantCulture);
    }

    public void UpdateSettings()
    {
        smoothingMaterial.SetFloat("_Band0Smoothness", bassSmoothingSlider.value);
        smoothingMaterial.SetFloat("_Band1Smoothness", lowerMidSmoothingSlider.value);
        smoothingMaterial.SetFloat("_Band2Smoothness", upperMidSmoothingSlider.value);
        smoothingMaterial.SetFloat("_Band3Smoothness", trebleSmoothingSlider.value);
        smoothingMaterial.SetFloat("_LightColorChordSmoothenss", colorChordSmoothingSlider.value);
        
        UpdateText();
    }

    public void ResetSettings()
    {
        bassSmoothingSlider.value = bassSmoothingInit;
        lowerMidSmoothingSlider.value = lowerMidSmoothingInit;
        upperMidSmoothingSlider.value = upperMidSmoothingInit;
        trebleSmoothingSlider.value = trebleSmoothingInit;
        colorChordSmoothingSlider.value = colorChordSmoothingInit;
    }
}
