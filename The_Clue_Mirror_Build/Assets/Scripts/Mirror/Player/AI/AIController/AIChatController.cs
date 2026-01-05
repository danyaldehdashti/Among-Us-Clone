using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class AIChatController : MonoBehaviour
{
    private AIHandler _aIHandler;
    private AIChatHandler _aIChatHandler;
    private AIVoteHandler _aIVoteHandler;
    private List<VotePlayer> _votePlayers = new List<VotePlayer>();
    private List<VotePlayer> _aliveVotePlayers = new List<VotePlayer>();
    private VotePlayer _targetPlayer;
    private VotePlayer _susPlayer;
    private VotePlayer _coverPlayer;

    #region ChatMessages
    private List<string> _targetChatmessages = new List<string> { "! Sus",
        "! was following me" ,
        "I think ! is the murderer",
        "! definitely is the murderer",
        "! ruining the game",
        "! Stop it",
        "! you think I didn't notice?",
        "! that's not really the way",
        "I ain't gonna play with you if you play like this !",
        "I'm not sure but I'm gonna vote you !",
        "We're gonna lose to this guy? !",
        "Even if you're not the murderer, I'm gonna vote you !",
        "you're just helping the murderers !",
        "! Extrmly SUS",
        "Not gonna lose to this ! guy",
        "If we don't kick !, we gonna lose",
        "!, Kick'em out",
        "if you trust me, kick ! out",
        "murderer or not, you gonna get kicked !",
        "!" };
        
        
        



    #endregion
    public void InitializeChatController(List<VotePlayer> votePlayers,
        AIHandler aIHandler, AIChatHandler aIChatHandler, AIVoteHandler aIVoteHandler)
    {
        _votePlayers = votePlayers;
        _aIHandler = aIHandler;
        _aIChatHandler = aIChatHandler;
        _aIVoteHandler = aIVoteHandler;
        GetAliveVotePlayers();
        PickAPlayerForAttitude(out _targetPlayer);


        StartCoroutine(SendChatMessagesCoroutine());
        Invoke(nameof(VoteToTarget), Random.Range(20, 45));
    }

    private void GetAliveVotePlayers()
    {
        foreach (var VotePlayer in _votePlayers)
        {
            if (VotePlayer.playerID == _aIHandler.InGameID) continue;
            if (!VotePlayer.isAlive) continue;
            _aliveVotePlayers.Add(VotePlayer);
        }
    }

    private void PickAPlayerForAttitude(out VotePlayer votePlayer)
    {
        if (_aliveVotePlayers.Count <= 0)
        {
            votePlayer = null; 
            return;
        }
        var randomIndex = Random.Range(0,_aliveVotePlayers.Count);
        var randomVotePlayer = _aliveVotePlayers[randomIndex];
        votePlayer = randomVotePlayer;
        _aliveVotePlayers.RemoveAt(randomIndex);
    }
    private void VoteToTarget() => _aIVoteHandler.VoteToPlayer(_targetPlayer.playerID);
    IEnumerator SendChatMessagesCoroutine()
    {
        while(true)
        {
            yield return new WaitForSeconds(Random.Range(8, 20));
            SendNewChatMessage();
        }
    }

    private void SendNewChatMessage()
    {
        var randomIndex = Random.Range(0, _targetChatmessages.Count);
        var randomChatMessage = _targetChatmessages[randomIndex];
        _targetChatmessages.RemoveAt(randomIndex);
        _aIChatHandler.SendChatMessage(randomChatMessage.Replace("!", _targetPlayer.playerName));
    }
}

