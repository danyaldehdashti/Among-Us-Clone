using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VentHandlerBehaviour : NetworkBehaviour
{
    [SyncVar(hook = (nameof(HandleVenting)))]
    private bool isVenting = false;
    public virtual bool IsVenting 
    { 
        get => isVenting; 
        [Server]
        set => isVenting = value; 
    }
    public GameObject CurrentVent { get; set; } = null;

    protected static readonly int VentInTriggerCharacter = Animator.StringToHash("ventIn");
    protected static readonly int VentOutTriggerCharacter = Animator.StringToHash("ventOut");

    protected static readonly int ventTriggerForVent = Animator.StringToHash("vent");

    protected Vent vent;

    public virtual void GetOutOfVent() { }

    public virtual void GetOutOfVentForReset() { }

    public virtual void GoInVent() { }

    public virtual void GoToOtherVent(int indexOfVent)
    {
        var linkedVent = vent.linkedVents[indexOfVent];
        transform.position = linkedVent.transform.position;
        CurrentVent = linkedVent;
        vent = linkedVent.GetComponent<Vent>();

    }

    public virtual void HandleVenting(bool oldValue, bool newValue) { }



}
