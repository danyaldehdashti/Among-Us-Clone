using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VotePlayerUI : MonoBehaviour
{
    public int playerID;
    public string playerName;

    [SerializeField] public  int portraitID;

    [SerializeField] public Sprite[] portraitSprites;

    [SerializeField] public Image myImage;

    [Header("Insert The Yes Button")]
    [SerializeField] public GameObject votePlayerButtonFinal;

    [SerializeField] public GameObject votePlayerButton;

    [SerializeField] public GameObject reportButton;

    [SerializeField] public Text playerNameUI;

    [SerializeField] public GameObject voteStarterIndicator;

    [SerializeField] public GameObject deadIndicator;

    [SerializeField] public List<Image> voters = new List<Image>();
    [SerializeField] public Text countOfVotesText;

    private VoteHandlerBehaviour myPlayerVoteManager;
    private DeathBehaviour myDeath;
        
    public void ShowTheVoters(List<int> votersPortraitID)
    {
        for (int i = 0; i < votersPortraitID.Count; i++)
        {
            voters[i].gameObject.SetActive(true);
            voters[i].sprite = portraitSprites[votersPortraitID[i]];
        }
    }
    public void VoteToThePlayer()
    {
        myPlayerVoteManager.VoteToPlayer(playerID);
    }

    public void InitializeVotePlayer()
    {

        myPlayerVoteManager = GetComponentInParent<VoteHandlerBehaviour>();
        myDeath = GetComponentInParent<DeathBehaviour>();
        if (myDeath.IsDead)
        {
            votePlayerButton.GetComponent<Button>().interactable = false;
        }

        playerNameUI.text = playerName;

        votePlayerButtonFinal.GetComponent<Button>().onClick.AddListener(() => VoteToThePlayer());

        myImage.GetComponent<Image>().sprite = portraitSprites[portraitID];

        countOfVotesText.text = string.Empty;
    }

    public void DeactivateVotePlayerButton()
    {
        votePlayerButton.GetComponent<Button>().interactable = false;
    }

    public void OnButtonReportPlayer()
    {
        ClientSend.ReportPlayer(playerName, ReportCause.BadLanguage);
        reportButton.SetActive(false);
        GetComponentInParent<VoteWindowManager>().ShowReportNotice();
    }
}
