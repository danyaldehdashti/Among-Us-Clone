using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AITrigger : TriggerBehaviour
{
    [SerializeField] private AIDeath _aIDeath;
    [SerializeField] private AIVoteHandler _aIVoteHandler;
    [SerializeField] private AIHandler _aIHandler;
    public override void OnTriggerEnter2D(Collider2D collision) 
    {
        if (!isServer) return;
        if (myRoleHandler.IsMurderer) return;
        var AIInteractable = collision.GetComponent<IAIVoteable>();
        if(AIInteractable!= null)
        {
            AIInteractable.AIVote(_aIDeath, _aIVoteHandler,_aIHandler);
        }
 
    }

    public override void OnTriggerExit2D(Collider2D collision) 
    {
        if (!isServer) return;

    }
}
