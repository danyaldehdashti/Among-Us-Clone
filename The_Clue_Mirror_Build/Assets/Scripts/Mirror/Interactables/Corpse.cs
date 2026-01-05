using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Corpse : NetworkBehaviour, IInteractable , IAIVoteable
{
    public static List<Corpse> allCorpses = new List<Corpse>();

    public void ActivateCorrespondingUIButton(CharacterUIHandler characterUIHandler, PlayerBehaviour playerHandler)
    {
        if (playerHandler.gameObject.GetComponent<DeathBehaviour>().IsDead) return;

        characterUIHandler.voteButton.interactable = true;
        characterUIHandler.isCorpseReport = true;
    }



    public void DeactivateCorrespondingUIButton(CharacterUIHandler characterUIHandler, PlayerBehaviour playerHandler)
    {
        characterUIHandler.voteButton.interactable = false;
        characterUIHandler.isCorpseReport = false;
    }
 
    private void Awake() => allCorpses.Add(this);

    private void OnDestroy() => allCorpses.Remove(this);

    public void AIVote(AIDeath deathBehaviour,AIVoteHandler aIVoteHandler,AIHandler aIHandler)
    {
        if (deathBehaviour.IsDead) return;
        aIVoteHandler.InitiateVoting(true, aIHandler.InGameID, false);

    }
}
