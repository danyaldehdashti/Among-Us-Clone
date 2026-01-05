using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerReportLobby : MonoBehaviour
{
    private string playerName = null;
    [Header("Dependency")]
    [SerializeField] private GameObject reportButton;


    private void OnEnable()
    {
        reportButton.SetActive(false);
    }
    public void GetPlayerNameAndSetUpReportButton(string playerName)
    {
        this.playerName = playerName;
        reportButton.SetActive(true);

    }
    public void DeactivateReportButton()
    {
        playerName = null;
        reportButton.SetActive(false);
    }
    public void OnButtonReportPlayer()
    {
        if (playerName == null) return;
        ClientSend.ReportPlayer(playerName, ReportCause.BadName);
        reportButton.SetActive(false);
        GetComponentInParent<LobbyUi>().ShowReportNotice();
    }
}
