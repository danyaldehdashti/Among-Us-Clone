using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleHandlerBehaviour : NetworkBehaviour
{
    [SyncVar(hook = nameof(MurdererHook))]
    private bool isMurderer;
    public virtual bool IsMurderer
    { 
        get => isMurderer;
        [Server]
        set => isMurderer = value;
    }
    
    [SyncVar(hook = nameof(DetectiveHook))]
    private bool isDetective;
    public virtual bool IsDetective
    {
        get => isDetective;
        [Server]
        set => isDetective = value;
    }

    [SyncVar(hook = nameof(VenterHook))]
    private bool isVenter;
    public virtual bool IsVenter
    {
        get => isVenter;
        [Server]
        set => isVenter = value;
    }
    public virtual void MurdererHook(bool oldValue, bool newValue) { }

    public virtual void DetectiveHook(bool oldValue, bool newValue) { }

    public virtual void VenterHook(bool oldValue, bool newValue) { }
   

}
