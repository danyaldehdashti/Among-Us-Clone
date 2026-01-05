using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
public class VoteHandlerBehaviour : NetworkBehaviour
{
    [Header("Base Dependencies")]
    [SerializeField] protected PlayerBehaviour myPlayerHandler;
    [SerializeField] protected ChatBehaviour myChatHandler;

    [SyncVar(hook = nameof(VoteRemainingTimeHook))]
    private int voteRemainingTime;

    public int VoteRemainingTime
    {
        get => voteRemainingTime;
        [Server]
        set => voteRemainingTime = value;  
    }


    [SyncVar]
    private bool hasUsedVoteButton = false;
    public bool HasUsedVoteButton {
        get => hasUsedVoteButton;
        [Server]
        set => hasUsedVoteButton = value; 
    }
    public virtual void VoteRemainingTimeHook(int oldTime, int newTime) { }

    public virtual void InitiateVoting(bool corpseReport, int voteStarterInGameID, bool isVoteButton) { }


    public virtual void VotingIsDone() { }


    public virtual void VoteStarted(List<VotePlayer> receivedVotePlayers, int voteStarterId,bool isCorpseReport) { }


    public virtual void FinalCountOfVotes(List<VoteResult> finalCountReceivedVotes, List<int> portraitIDofSkippers) { }

    public virtual void PlayerIsGettingKicked(string playerName, string role) { }

    public virtual void NoLongerAcceptingVotes() { }

    public virtual void VoteExtensionCalled() { }


    public virtual void VoteToExtension(bool agree) { }


    public virtual void VoteToPlayer(int playerID) { }

   

    

}
