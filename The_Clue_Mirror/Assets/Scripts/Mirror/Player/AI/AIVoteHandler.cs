using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIVoteHandler : VoteHandlerBehaviour
{
    private AIChatController _chatController;
    public override void InitiateVoting(bool corpseReport, int voteStarterInGameID, bool isVoteButton)
    {
        if (corpseReport)
        {
            ((MyNetworkManager)NetworkManager.singleton).SpawnVoteManager(corpseReport, voteStarterInGameID);
            return;
        }

    }
    public override void VotingIsDone() => Destroy(_chatController);

    public override void VoteStarted(List<VotePlayer> receivedVotePlayers, int voteStarterId,bool isCorpseReport)
    {
        _chatController = gameObject.AddComponent<AIChatController>();
        _chatController.InitializeChatController(receivedVotePlayers,
            (AIHandler) myPlayerHandler,(AIChatHandler) myChatHandler, this);
    }
    public override void VoteToPlayer(int playerID)
    {
        var voteManager = FindObjectOfType<VoteManager>();

        voteManager.VoteToPlayer(myPlayerHandler.InGameID, playerID);
        int remainingVotesToBeCast = voteManager.GetCountOfPlayersWhoHaveNotVoted();
        myChatHandler.SendVoteMessage(remainingVotesToBeCast);
        
    }
}
