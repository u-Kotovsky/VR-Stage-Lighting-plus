using UnityEngine;
#if UDONSHARP
using UdonSharp;
using VRC.SDKBase;
using VRC.Udon;

#if UNITY_EDITOR && !COMPILER_UDONSHARP 
using UdonSharpEditor;
#endif
#endif

namespace VRSL
{
    public class TargetFollower : 
#if UDONSHARP
    UdonSharpBehaviour
#else
    MonoBehaviour
#endif
    {
        [Tooltip ("Enable this to follow whoever owns this object. Change the owner of this object to change who this object follows.")]
        public bool followOwner;

#if UDONSHARP
        private void Update() 
        {
            if (Networking.GetOwner(gameObject) != null && followOwner)
            {
                transform.position = Networking.GetOwner(gameObject).GetPosition();
            }
        }
#endif
        
#if UNITY_EDITOR && !COMPILER_UDONSHARP
            private void OnDrawGizmos()
            {
#if UDONSHARP
                #pragma warning disable 0618 //suppressing obsoletion warnings
                this.UpdateProxy(ProxySerializationPolicy.RootOnly);
                #pragma warning restore 0618 //suppressing obsoletion warnings
#endif
                Gizmos.color = Color.white;
                Gizmos.DrawWireSphere(transform.position, 0.25f);
            }
#endif
    }
}


