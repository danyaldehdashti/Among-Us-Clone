using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIHandler : PlayerBehaviour
{
    public override int InGameID 
    { 
        get => base.InGameID;
        [Server]
        set 
        {
            InGameIdHook(inGameID, value);
            inGameID = value;

        } 
    }
    public override void InGameIdHook(int oldID, int newID)
    {
        if (!isServer) return;


    }

    public override void SetPositionAndFixLight(Vector3 position)
    {
        transform.position = position;
    }
}   
