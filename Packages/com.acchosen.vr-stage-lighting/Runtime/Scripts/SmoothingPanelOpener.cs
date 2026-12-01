using UnityEngine;

#if UDONSHARP
using UdonSharp;
using VRC.SDKBase;
using VRC.Udon;
#endif

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class SmoothingPanelOpener : 
#if UDONSHARP
    UdonSharpBehaviour
#else
    MonoBehaviour
#endif
{
    public Animator animator;
    public bool isOpen;

    private void Start()
    {
        isOpen = false;
        ClosePanel();
    }

    private void OpenPanel()
    {
        animator.SetBool("isOpen", true);
    }

    private void ClosePanel()
    {
        animator.SetBool("isOpen", false);
    }

#if UDONSHARP
    public override void Interact()
#else
    public void Interact()
#endif
    {
        isOpen = !isOpen;
        if (isOpen)
        {
            OpenPanel();
        }
        else
        {
            ClosePanel();
        }
    }
}