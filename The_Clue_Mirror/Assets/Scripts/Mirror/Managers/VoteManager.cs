using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
public class VotePlayer
{
    public int playerID = -1;
    public string playerName = string.Empty;
    public bool votedExtension = false;
    public bool voted = false;
    public int numberOfVotesToThisPlayer = 0;
    public List<int> portraitIDOfVoters = new List<int>();
    /// <summary>
    /// This means if he can take part in the voting
    /// </summary>
    public bool isAlive = false;
    public int portraitID = 0;

    public bool isMurderer = false;
}
public class VoteResult
{
    public int playerID = -1;
    public int countOfVotes = 0;
    public List<int> portraitIDOfVoters = new List<int>();
}
public class VoteManager : NetworkBehaviour
{
    [SerializeField] public float startingVoteTime;
    [SerializeField] public int voteExtensionCallTime = 30;

    private int eligibleVoters = 0;
    private int currentlyVoted = 0;

    public float remainingVoteTime;

    public string thePlayerNameThatisGettingKicked;
    public int voteStarterInGameID = -1;

    private bool voteExtensionCalled = false;
    private int voteExtensionVoteResult = 0;
    private int voteExtensionVoteCount = 0;
    bool isVotingDone = false;
    private List<int> portraitIdOfSkippers = new List<int>();
    private GameManager gameManager;

    /// <summary>
    /// This Is Used To Hide Murderes, This Data Doesn't Show Who The Murderer is, and it's only used for this reason
    /// </summary>
    private List<VotePlayer> votePlayersForDetectives = new List<VotePlayer>();
    /// <summary>
    /// This Is Used To Send The Data for Murderers and used in Other Places
    /// </summary>
    private List<VotePlayer> votePlayersForMurderers = new List<VotePlayer>();


    private List<VoteResult> finalCountOfVotes = new List<VoteResult>();

    public bool IsCorpseReport { get; set; } = false;

    public override void OnStartServer()
    {
        base.OnStartServer();
        
        gameManager = FindObjectOfType<GameManager>();

        InitializeVoters();

        gameManager.SetPlayerPositionsToStartingPositions();

        gameManager.StopGameForVote();

        
        SendVoteInfoToPlayers();


        remainingVoteTime = startingVoteTime;

        

        DestroyCorpses();
    }

    private void SendVoteInfoToPlayers()
    {
        for (int i = 0; i < votePlayersForDetectives.Count; i++)
        {
            var currentVotePlayerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[votePlayersForDetectives[i].playerID];
            var votePlayerComponentManager = currentVotePlayerObject.GetComponent<ComponentManager>();

            if (votePlayerComponentManager.roleHandler.IsDetective || votePlayerComponentManager.roleHandler.IsVenter)
            {
                votePlayerComponentManager.playerVoteManager.VoteStarted(votePlayersForDetectives,voteStarterInGameID, IsCorpseReport);
            }

            else if (votePlayerComponentManager.roleHandler.IsMurderer)
            {
                votePlayerComponentManager.playerVoteManager.VoteStarted(votePlayersForMurderers,voteStarterInGameID,IsCorpseReport);
            }


        }
    }

    private static void DestroyCorpses()
    {
        var allCorpses = Corpse.allCorpses;
        for (int i = 0; i < allCorpses.Count; i++)
        {
            NetworkServer.Destroy(allCorpses[i].gameObject);
        }
    }

    private void Update()
    {
        if(!isVotingDone)
        {
            remainingVoteTime -= Time.deltaTime;
            if(remainingVoteTime <= voteExtensionCallTime  && remainingVoteTime >= voteExtensionCallTime - 1)
            {
                ExtendVoteCall();
            }
            //Todo: Send Timer For Vote To Players
            for (int i = 0; i < votePlayersForMurderers.Count; i++)
            {
                var currentVotePlayerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[votePlayersForMurderers[i].playerID];
                var currentVotePlayerHandler = currentVotePlayerObject.GetComponent<VoteHandlerBehaviour>();

                currentVotePlayerHandler.VoteRemainingTime = (int)remainingVoteTime;
            }

            if (remainingVoteTime < 0)
            {
                isVotingDone = true;
                //Todo: Send CountOfVotes To Each Player Done
                int eligibleVotes = 0;
                for (int i = 0; i < votePlayersForMurderers.Count; i++)
                {
                    VoteResult countOfVote = new VoteResult
                    {
                        playerID = votePlayersForMurderers[i].playerID,
                        countOfVotes = votePlayersForMurderers[i].numberOfVotesToThisPlayer,
                        portraitIDOfVoters = votePlayersForMurderers[i].portraitIDOfVoters
                    };
                    if (votePlayersForMurderers[i].isAlive)
                    {
                        eligibleVotes++;
                    }
                    finalCountOfVotes.Add(countOfVote);

                }
                for (int i = 0; i < votePlayersForMurderers.Count; i++)
                {
                    var currentVotePlayerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[votePlayersForMurderers[i].playerID];
                    var curentPlayerVoteManager = currentVotePlayerObject.GetComponent<VoteHandlerBehaviour>();

                    curentPlayerVoteManager.FinalCountOfVotes(finalCountOfVotes,portraitIdOfSkippers);
                }
                StartCoroutine(WaitAndThenKickPlayers(eligibleVotes));
            }
        }

    }

    private void ExtendVoteCall()
    {
        if (voteExtensionCalled == false)
        {
            voteExtensionCalled = true;
            for (int i = 0; i < votePlayersForMurderers.Count; i++)
            {
                if (!votePlayersForMurderers[i].isAlive) continue;
                var currentVotePlayerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[votePlayersForMurderers[i].playerID];
                var curentPlayerVoteManager = currentVotePlayerObject.GetComponent<VoteHandlerBehaviour>();
                curentPlayerVoteManager.VoteExtensionCalled();
            }
        }
    }

    private void CalculateVotesAndKick(int eligibleVotes)
    {
        List<VoteResult> sortedcountOfVotes = finalCountOfVotes.OrderBy(o => o.countOfVotes).ToList();

        int halfOfVotes = eligibleVotes / 2;
        if(portraitIdOfSkippers.Count>halfOfVotes)
        {
            TellingClientsThatPlayerIsGettingKicked(string.Empty,string.Empty);
            return;
        }
        if (sortedcountOfVotes[sortedcountOfVotes.Count - 1].countOfVotes >= halfOfVotes)
        {
            if(sortedcountOfVotes.Count<=1)
            {
                TellingClientsThatPlayerIsGettingKicked(string.Empty,string.Empty);
            }
            else if (sortedcountOfVotes[sortedcountOfVotes.Count - 1].countOfVotes == sortedcountOfVotes[sortedcountOfVotes.Count - 2].countOfVotes)
            {
                TellingClientsThatPlayerIsGettingKicked(string.Empty,string.Empty);

            }
            else
            {
                
                var kickedPlayerID = sortedcountOfVotes[sortedcountOfVotes.Count - 1].playerID;
                var currentVotePlayerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[kickedPlayerID];
                PlayerBehaviour currentVotePlayerHandler = currentVotePlayerObject.GetComponent<PlayerBehaviour>();
                var currentPlayer = currentVotePlayerObject.GetComponent<RoleHandlerBehaviour>();
                thePlayerNameThatisGettingKicked = currentVotePlayerHandler.PlayerName;
                string role = string.Empty;
                if (currentPlayer.IsVenter) role = "Detective";
                if (currentPlayer.IsMurderer) role = "Murderer";
                if (currentPlayer.IsDetective) role = "Guest";

                
                TellingClientsThatPlayerIsGettingKicked(thePlayerNameThatisGettingKicked,role);
                


                gameManager.KickPlayer(kickedPlayerID);
                currentVotePlayerObject.GetComponent<DeathBehaviour>().KickedByVote = true;
            }
        }
        else
        {
            TellingClientsThatPlayerIsGettingKicked(string.Empty,string.Empty);
        }
    }

    public void PlayerDisconnected(int inGameID)
    {
        for (int i = 0; i < votePlayersForMurderers.Count; i++)
        {
            if(votePlayersForMurderers[i].playerID == inGameID)
            {
                votePlayersForMurderers.RemoveAt(i);
                if(votePlayersForMurderers[i].isAlive && !votePlayersForMurderers[i].voted)
                {
                    eligibleVoters--;
                    if (currentlyVoted == eligibleVoters)
                    {
                        remainingVoteTime = 5f;
                    }
                }
                break;
            }
        }
        for (int i = 0; i < votePlayersForDetectives.Count; i++)
        {
            if(votePlayersForDetectives[i].playerID == inGameID)
            {
                votePlayersForDetectives.RemoveAt(i);
                if (votePlayersForDetectives[i].isAlive && !votePlayersForDetectives[i].voted)
                {
                    eligibleVoters--;
                    if (currentlyVoted == eligibleVoters)
                    {
                        remainingVoteTime = 5f;
                    }
                }
                break;
            }
        }
    }

    private void TellingClientsThatPlayerIsGettingKicked(string name,string role)
    {
        
        for (int i = 0; i < votePlayersForMurderers.Count; i++)
        {
            var currentVotePlayerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[votePlayersForMurderers[i].playerID];
            var currentPlayerVoteManager = currentVotePlayerObject.GetComponent<VoteHandlerBehaviour>();

            currentPlayerVoteManager.PlayerIsGettingKicked(name,role);
        }

        for (int i = 0; i < votePlayersForDetectives.Count; i++)
        {
            var currentVotePlayerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[votePlayersForDetectives[i].playerID];
            var currentPlayerVoteManager = currentVotePlayerObject.GetComponent<VoteHandlerBehaviour>();

            currentPlayerVoteManager.PlayerIsGettingKicked(name,role);
        }
    }
    public void VoteToExtend(int IdOfVoter,bool agree)
    {
        for (int i = 0; i < votePlayersForMurderers.Count; i++)
        {
            if(IdOfVoter == votePlayersForMurderers[i].playerID && !votePlayersForMurderers[i].votedExtension)
            {
                votePlayersForMurderers[i].votedExtension = true;
                if (agree) voteExtensionVoteResult++;
                else voteExtensionVoteResult--;
                voteExtensionVoteCount++;
                if(voteExtensionVoteCount == eligibleVoters && !isVotingDone && voteExtensionVoteResult>0)
                {
                    remainingVoteTime = startingVoteTime;
                }
                return;
            }
        }
    }
    private void VoteIsDoneAndDestroyVoteManager()
    {
        for (int i = 0; i < votePlayersForMurderers.Count; i++)
        {
            var currentPlayerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[votePlayersForMurderers[i].playerID];
            var currentPlayerVoteManager = currentPlayerObject.GetComponent<VoteHandlerBehaviour>();

            currentPlayerVoteManager.VotingIsDone();
        }
        for (int i = 0; i < votePlayersForDetectives.Count; i++)
        {
            var currentPlayerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[votePlayersForDetectives[i].playerID];
            var currentPlayerVoteManager = currentPlayerObject.GetComponent<VoteHandlerBehaviour>();

            currentPlayerVoteManager.VotingIsDone();
        }

        gameManager.ResetCoolDownForVoteButtonAndCheckForWin();

        Destroy(gameObject);
    }

    private void InitializeVoters()
    {
        eligibleVoters = 0;
        currentlyVoted = 0;
        var tempListForDetectives = new List<VotePlayer>();
        var tempListForMurderers = new List<VotePlayer>();
            for (int i = 0; i < gameManager.murdererInfos.Count; i++)
        {
            VotePlayer newVotePlayer = new VotePlayer
            {
                playerID = gameManager.murdererInfos[i].murdererID,
                isAlive = gameManager.murdererInfos[i].alive,
                voted = false,
                numberOfVotesToThisPlayer = 0,
                playerName = gameManager.murdererInfos[i].murdererName,
                isMurderer = false,
                portraitID = gameManager.murdererInfos[i].characterID
            };
            if(newVotePlayer.isAlive)
            {
                eligibleVoters++;
            }

            tempListForDetectives.Add(newVotePlayer);
            //If You Change NewVotePlayer here, the one ins votePlayerForDetectives Also Changes this Is why I'm adding another so it won't get messed up
            //Also This Is Very Weird
            VotePlayer votePlayerForMurderer = new VotePlayer
            {
                playerID = gameManager.murdererInfos[i].murdererID,
                isAlive = gameManager.murdererInfos[i].alive,
                voted = false,
                numberOfVotesToThisPlayer = 0,
                playerName = gameManager.murdererInfos[i].murdererName,
                isMurderer = true,
                portraitID = gameManager.murdererInfos[i].characterID
            };
            tempListForMurderers.Add(votePlayerForMurderer);
        }

        for (int i = 0; i < gameManager.detectiveInfos.Count; i++)
        {
            VotePlayer newVotePlayer = new VotePlayer
            {
                playerID = gameManager.detectiveInfos[i].detectiveID,
                isAlive = gameManager.detectiveInfos[i].alive,
                voted = false,
                numberOfVotesToThisPlayer = 0,
                playerName = gameManager.detectiveInfos[i].detectiveName,
                portraitID = gameManager.detectiveInfos[i].characterID
            };
            if (newVotePlayer.isAlive)
            {
                eligibleVoters++;
            }
            tempListForDetectives.Add(newVotePlayer);

            tempListForMurderers.Add(newVotePlayer);
        }
        while(tempListForDetectives.Count!=0)
        {
            var randomIndex = Random.Range(0, tempListForDetectives.Count);
            votePlayersForDetectives.Add(tempListForDetectives[randomIndex]);
            votePlayersForMurderers.Add(tempListForMurderers[randomIndex]);
            tempListForDetectives.RemoveAt(randomIndex);
            tempListForMurderers.RemoveAt(randomIndex);
        }

    }

    public void VoteToPlayer(int voterID,int votedID)
    {
        if(remainingVoteTime<0)
            return;
 
        for(int i=0;i<votePlayersForMurderers.Count;i++)
        {
            if(votePlayersForMurderers[i].playerID==voterID)
            {
                if(votePlayersForMurderers[i].voted)
                {
                    return;
                }

                votePlayersForMurderers[i].voted = true;

                var currentVotePlayerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[votePlayersForMurderers[i].playerID];
                var currentPlayerVoteManager = currentVotePlayerObject.GetComponent<VoteHandlerBehaviour>();

                currentPlayerVoteManager.NoLongerAcceptingVotes();
                //player Voted to Skip
                if (votedID == -1)
                {
                    portraitIdOfSkippers.Add(votePlayersForMurderers[i].portraitID);
                    currentlyVoted++;
                    if (currentlyVoted == eligibleVoters)
                    {
                        remainingVoteTime = 5f;
                    }
                    return;
                }

                for (int j=0;j<votePlayersForMurderers.Count;j++)
                {
                    if(votePlayersForMurderers[j].playerID == votedID)
                    {
                        votePlayersForMurderers[j].numberOfVotesToThisPlayer++;
                        votePlayersForMurderers[j].portraitIDOfVoters.Add(votePlayersForMurderers[i].portraitID);
                        currentlyVoted++;
                        if (currentlyVoted == eligibleVoters)
                        {
                            remainingVoteTime = 5f;
                        }
                        return;
                    }
                }

            }
        }
    }

    IEnumerator WaitAndThenKickPlayers(int eligibleVotes)
    {
        yield return new WaitForSeconds(5f);

        CalculateVotesAndKick(eligibleVotes);

        yield return new WaitForSeconds(5f);

        gameManager.StartGameAfterVote();

        VoteIsDoneAndDestroyVoteManager();
    }

    public int GetCountOfPlayersWhoHaveNotVoted()
    {
        return eligibleVoters - currentlyVoted;
    }
}
