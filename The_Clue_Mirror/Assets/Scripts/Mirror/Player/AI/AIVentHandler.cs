using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIVentHandler : VentHandlerBehaviour
{
    public override bool IsVenting 
    {
        get => base.IsVenting;
        [Server]
        set
        {
            HandleVenting(false, value);
            base.IsVenting = value;
        }
        
    }
    public override void GetOutOfVent() { }

    public override void GetOutOfVentForReset() { }

    public override void GoInVent() { }
    public override void GoToOtherVent(int indexOfVent)
    {
        base.GoToOtherVent(indexOfVent);
    }
    public override void HandleVenting(bool oldValue, bool newValue)
    {
        //This One Is Hard
    }
}
