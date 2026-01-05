using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class ChatBehaviour : NetworkBehaviour
{
    [Header("Dependencies")]
    [SerializeField] protected NameHandlerBehaviour myPlayerNameHandler;
    [SerializeField] protected CharacterHandlerBehaviour myCharacterHandler;
    [SerializeField] protected DeathBehaviour myDeath;
    public static event Action<NameHandlerBehaviour, string,int> OnMessage;
    public virtual void SendChatMessage(string message) { }

    [Server]
    public void SendVoteMessage(int remainingVotesToBeCast)
    {
        if (myDeath.IsDead) return;
        var message = "I cast my vote " + remainingVotesToBeCast + " remaining votes.";
        RpcReceive(message, myCharacterHandler.CharacterCode);

    }
    [ClientRpc]
    public void RpcReceive(string message, int characterCode) => OnMessage?.Invoke(myPlayerNameHandler, message, characterCode);


}
