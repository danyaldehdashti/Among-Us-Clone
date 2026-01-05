using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using TMPro;

public class KillHandlerBehaviour : NetworkBehaviour
{
    [SyncVar(hook = nameof(KillCooldownRemainingHook))]
    private float killCooldownRemaining;

    public float KillCooldownRemaining
    {
        get => killCooldownRemaining;
        [Server]
        set => killCooldownRemaining = value;
    }
    public List<PlayerBehaviour> targets = new List<PlayerBehaviour>();


    public virtual void KillCooldownRemainingHook(float oldValue, float newValue)
    { }
    public virtual void Kill()
    { }

    public virtual void SetPositionToCorpse(float x, float y) { }

}
