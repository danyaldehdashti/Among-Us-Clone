using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VoteButton : NetworkBehaviour , IInteractable
{
    public static VoteButton voteButton;

    [SyncVar]
    private float voteButtonTimeRemaining = 60;
    public float VoteButtonTimeRemaining
    {
        get => voteButtonTimeRemaining;
        [Server]
        set => voteButtonTimeRemaining = value;
    }


    public void ActivateCorrespondingUIButton(CharacterUIHandler characterUIHandler, PlayerBehaviour playerHandler)
    {
        if (playerHandler.gameObject.GetComponent<DeathBehaviour>().IsDead) return;
        
        if (playerHandler.gameObject.GetComponent<VoteHandlerBehaviour>().HasUsedVoteButton) return;
        if (VoteButtonTimeRemaining <= 0 && Time.time - playerHandler.StartGameTime >= 30)
        {
            characterUIHandler.voteButton.interactable = true;
            characterUIHandler.isVoteButton = true;
        }
    }

    public void DeactivateCorrespondingUIButton(CharacterUIHandler characterUIHandler, PlayerBehaviour playerHandler)
    {
        characterUIHandler.voteButton.interactable = false;
        characterUIHandler.isVoteButton = false;
    }


    private void Awake()
    {
        voteButton = this;
    }
    private void OnDestroy()
    {
        voteButton = null;
    }
}
