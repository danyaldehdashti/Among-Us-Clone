using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapColliderHandler : NetworkBehaviour
{
    [Server]
    public void DeactivateWalls()
    {
        gameObject.SetActive(false);
        RpcDeactivateWalls();
    }
    [ClientRpc]
    public void RpcDeactivateWalls() => gameObject.SetActive(false);
    
    [Server]
    public void ActivateWalls()
    {
        gameObject.SetActive(true);
        RpcActivateWalls();
    }
    [ClientRpc]
    public void RpcActivateWalls() => gameObject.SetActive(true);

}
