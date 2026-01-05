using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestNetworkManager : NetworkManager
{
    [SerializeField] private  TestListSender _testListSender;
    public override void OnServerAddPlayer(NetworkConnection conn)
    {
        base.OnServerAddPlayer(conn);

        Debug.Log("NetworkManager");
        _testListSender.GetPlayerObject(conn.identity.gameObject);
    }
}
