using System.Collections;
using System.Collections.Generic;
using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUi : MonoBehaviour
{
    [Header("LobbyDisplay")]

    [SerializeField] private List<PlayerReportLobby> playerReportHandlers = new List<PlayerReportLobby>();

    [SerializeField] private List<TMP_Text> playerNames = new List<TMP_Text>();

    [SerializeField] private List<Image> playerChars = new List<Image>();

    [SerializeField] private List<Sprite> chars = new List<Sprite>();

    [SerializeField] private Sprite nullSprite = null;
    [Header("IFader")]
    [SerializeField] private GameObject reportNotice;

    public GameObject setting = null;

    public GameObject hower = null;
    [Header("Dependencies")]
    public TMP_Text mathIdText;

    public Button shareButton = null;

    public Button exitButton; 
    
    public Button startButton = null; 
    
    public Button settingButton = null;
    //Adivery Replacement
    private void Start()
    {
        
    }

    public void UpdateAllLobby(List<PlayerData> players)
    {
        for (int i = 0; i < playerNames.Count; i++)
        {
            playerNames[i].text ="";
            playerChars[i].sprite = nullSprite;
            playerReportHandlers[i].DeactivateReportButton();
        }
        
        for (int i = 0; i < players.Count; i++)
        {
            
            playerNames[i].text = players[i].PlayerName;
            
            playerChars[i].sprite = chars[players[i].CharacterCode];
            playerReportHandlers[i].GetPlayerNameAndSetUpReportButton(players[i].PlayerName);
        }
    }
    public void ShowReportNotice() => reportNotice.GetComponent<IFader>().FadeAfterTime();
}
