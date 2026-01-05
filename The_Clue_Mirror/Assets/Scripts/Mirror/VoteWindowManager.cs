using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Mirror;


public class VoteWindowManager : MonoBehaviour
{
    [Header("Starting Notification")]
    [SerializeField] private Image voteStarterPortrait;
    [SerializeField] private TMP_Text startingVoteText;

    [SerializeField] GameObject votePlayerUIPrefab;
    [SerializeField] GameObject votePlayerUIParent;

    [SerializeField] GameObject voteExtensionWindow;

    [SerializeField] public TMP_Text timeRemainingText;
    [SerializeField] private Text playerNameToBeKicked;

    [Header("IFADER")]
    [SerializeField] private GameObject reportNotice;
    

    [SerializeField] private Button skipVoteButton;
    [Header("Skippers")]
    [SerializeField] private GameObject voteSkippersParent;
    [SerializeField] private List<Image> voteSkippers;
    [Header("Image")]
    [SerializeField] private List<Sprite> characterPortraits;
    public List<VotePlayerUI> votePlayerUIs = new List<VotePlayerUI>();

    public void InitializeVoteWindow(int portraitIDOfStarter,bool isCorpseReport)
    {
        voteStarterPortrait.sprite = characterPortraits[portraitIDOfStarter];
        var message = isCorpseReport ? 
            "A Corpse Has Been Found, Time To Commune..." :
            "Emergency Meeting, Time To Commune...";
        startingVoteText.text = message;
    }
    public void VoteIsDone()
    {
        Destroy(gameObject);
    }
    public void SpawnVoteButtonsForEachPlayer(List<VotePlayer> receivedVotePlayers,int voteStarterID)
    {
        if(NetworkClient.connection.identity.GetComponent<DeathBehaviour>().IsDead) skipVoteButton.interactable = false;
        for (int i=0;i<receivedVotePlayers.Count;i++)
        {
            var instantiatedVotePlayerUI = Instantiate(votePlayerUIPrefab, votePlayerUIParent.transform);

            var votePlayerUI =  instantiatedVotePlayerUI.GetComponent<VotePlayerUI>();

            votePlayerUIs.Add(votePlayerUI);

            votePlayerUI.playerID = receivedVotePlayers[i].playerID;
            votePlayerUI.playerName = receivedVotePlayers[i].playerName;

            if (receivedVotePlayers[i].playerID == voteStarterID) votePlayerUI.voteStarterIndicator.SetActive(true);

            if(receivedVotePlayers[i].isMurderer)
            {
                votePlayerUI.playerNameUI.color = Color.red;
            }

            votePlayerUI.portraitID = receivedVotePlayers[i].portraitID;

            votePlayerUI.InitializeVotePlayer();

            if(receivedVotePlayers[i].isAlive == false)
            {
                votePlayerUI.votePlayerButtonFinal.GetComponent<Button>().interactable = false;
                votePlayerUI.votePlayerButton.GetComponent<Button>().interactable = false;
                votePlayerUI.countOfVotesText.gameObject.SetActive(false);
                votePlayerUI.deadIndicator.SetActive(true);
            }

        }
    }

    public void ShowFinalCountOfVotes(List<VoteResult> receivedCountOfVotes,List<int> portraitIdofSkippers)
    {
        if (portraitIdofSkippers.Count >= 1) voteSkippersParent.SetActive(true);
        for (int i = 0; i < portraitIdofSkippers.Count; i++)
        {
            voteSkippers[i].gameObject.SetActive(true);
            voteSkippers[i].sprite = characterPortraits[portraitIdofSkippers[i]];
        }
        for(int i=0;i<receivedCountOfVotes.Count;i++)
        {
            for(int j=0;j<votePlayerUIs.Count;j++)
            {
                if(votePlayerUIs[j].playerID == receivedCountOfVotes[i].playerID)
                {
                    votePlayerUIs[j].ShowTheVoters(receivedCountOfVotes[i].portraitIDOfVoters);
                }
            }
        }
    }

    public void DeactivateAllVoteButtons()
    {
        for(int i=0;i<votePlayerUIs.Count;i++)
        {
            votePlayerUIs[i].DeactivateVotePlayerButton();
        }
        skipVoteButton.interactable = false;
    }
    public void ShowReportNotice() => reportNotice.GetComponent<IFader>().FadeAfterTime();
    public void SpawnVoteExtensionWindow()
    {
        voteExtensionWindow.SetActive(true);
    }
    public void OnButtonAgreeExtension()
    {
        voteExtensionWindow.SetActive(false);
        NetworkClient.connection.identity.GetComponent<VoteHandlerBehaviour>().VoteToExtension(true);
    }
    public void OnButtonDisagreeExtension()
    {
        voteExtensionWindow.SetActive(false);
        NetworkClient.connection.identity.GetComponent<VoteHandlerBehaviour>().VoteToExtension(false);
    }
    public void OnButtonSkipVote()
    {
        NetworkClient.connection.identity.GetComponent<VoteHandlerBehaviour>().VoteToPlayer(-1);
    }
}
