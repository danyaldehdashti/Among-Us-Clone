using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerVoteHandler : VoteHandlerBehaviour
{
    [Header("Dependencies")]
    [SerializeField] CharacterUIHandler myCharacterUIHandler;


   
    public override void VoteRemainingTimeHook(int oldTime, int newTime)
    {
        if (!isLocalPlayer) return;
        myCharacterUIHandler.UpdateVoteTime(newTime);
    }
    public override void InitiateVoting(bool corpseReport, int voteStarterInGameID, bool isVoteButton) =>
        CMDInitiateVoting(corpseReport, voteStarterInGameID, isVoteButton);


    public override void VotingIsDone() => TargetVotingIsDone();
    [TargetRpc]
    public void TargetVotingIsDone() => myCharacterUIHandler.VoteIsDone();

    public override void VoteStarted(List<VotePlayer> receivedVotePlayers, int voteStarterId,bool isCorpseReport) =>
        TargetSpawnVoteUI(receivedVotePlayers, voteStarterId,isCorpseReport);
    [TargetRpc]
    public void TargetSpawnVoteUI(List<VotePlayer> receivedVotePlayers, int voteStarterId, bool isCorpseReport) => 
        myCharacterUIHandler.SpawnVoteWindowUI(receivedVotePlayers, voteStarterId, isCorpseReport);

    public override void FinalCountOfVotes(List<VoteResult> finalCountReceivedVotes, List<int> portraitIDofSkippers) =>
        TargetShowFinalCountOfVotes(finalCountReceivedVotes, portraitIDofSkippers);
    [TargetRpc]
    public void TargetShowFinalCountOfVotes(List<VoteResult> finalCountReceivedVotes, List<int> portraitIDofSkippers) => 
        myCharacterUIHandler.ShowFinalCountOfVotes(finalCountReceivedVotes, portraitIDofSkippers);
    public override void PlayerIsGettingKicked(string playerName,string role) =>
        TargetPlayerIsGettingKicked(playerName, role);
    [TargetRpc]
    public void TargetPlayerIsGettingKicked(string playerName,string role)
    {
        string message;
        if (playerName!=string.Empty)
        {
            message =  playerName + " is getting kicked.";
            message += "They were a " + role;
        }
        else
        {
            message = "No one is getting kicked.";
        }
        myCharacterUIHandler.ShowEndVoteNotification(message);
    }

    public override void NoLongerAcceptingVotes() => TargetDeactivateVoteButtons();
    [TargetRpc]
    public void TargetDeactivateVoteButtons() => myCharacterUIHandler.DeactivateVoteButtons();
    public override void VoteExtensionCalled() => TargetVoteExtensionCalled();
    [TargetRpc]
    public void TargetVoteExtensionCalled() => myCharacterUIHandler.SpawnVoteExtension();

    public override void VoteToExtension(bool agree) => CmdVoteExtension(agree);
    [Command]
    public void CmdVoteExtension(bool agree) => 
        FindObjectOfType<VoteManager>().VoteToExtend(myPlayerHandler.InGameID, agree);

    public override void VoteToPlayer(int playerID) => CMDVoteToPlayer(playerID);

    [Command]
    public void CMDVoteToPlayer(int votedPlayerID)
    {

        var voteManager = FindObjectOfType<VoteManager>();

        voteManager.VoteToPlayer(myPlayerHandler.InGameID, votedPlayerID);
        int remainingVotesToBeCast = voteManager.GetCountOfPlayersWhoHaveNotVoted();
        myChatHandler.SendVoteMessage(remainingVotesToBeCast);
    }

    [Command]
    void CMDInitiateVoting(bool corpseReport, int voteStarterInGameId, bool isVoteButton)
    {
        if (corpseReport)
        {
            ((MyNetworkManager)NetworkManager.singleton).SpawnVoteManager(corpseReport, voteStarterInGameId);
            return;
        }
        if (isVoteButton)
        {
            if (HasUsedVoteButton) return;
            ((MyNetworkManager)NetworkManager.singleton).SpawnVoteManager(corpseReport, voteStarterInGameId);
            HasUsedVoteButton = true;
            return;
        }

    }
}
