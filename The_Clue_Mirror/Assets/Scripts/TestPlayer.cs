using Mirror;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestPlayer : NetworkBehaviour
{
    [TargetRpc]
    public void TargetSendInts(TestNetworkDTO testNetworkDTO)
    {
        Debug.Log("struct From Server");
        Debug.Log(testNetworkDTO.firstInt);
        Debug.Log(testNetworkDTO.secondInt);
    }
}
