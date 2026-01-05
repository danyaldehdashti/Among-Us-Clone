using Mirror;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NameHandlerBehaviour : NetworkBehaviour
{

    [SyncVar]
    private string playerName;
    public string PlayerName
    {
        get => playerName;
        [Server]
        set => playerName = value;
    }
    [Header("Object Dependency")]
    [SerializeField] public TMP_Text myNameText;

    [SerializeField] private Canvas nameCanvas;

    public override void OnStartClient()
    {


        if (PlayerName != null)
        {
            myNameText.text = PlayerName;
        }


    }

    public void SetCanvasToVent()
    {
        nameCanvas.GetComponent<Canvas>().sortingLayerName = "Vent";
    }
    public void SetCanvasToDefault()
    {
        nameCanvas.GetComponent<Canvas>().sortingLayerName = "Default";
    }

    public virtual void SetName(string name) => myNameText.text = name;

    [ClientRpc]
    public  void RPCSetMyName(string name)
    {
        myNameText.text = name;
    }

    public void SetLayerToPlayers()
    {
        nameCanvas.gameObject.layer = 7;
        myNameText.gameObject.layer = 7;
    }
    public void SetLayerToGhosts()
    {
        nameCanvas.gameObject.layer = 3;
        myNameText.gameObject.layer = 3;
    }
}
