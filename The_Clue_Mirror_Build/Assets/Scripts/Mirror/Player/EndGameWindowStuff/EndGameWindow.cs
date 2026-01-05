using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using UnityEngine.UI;

public class EndGameWindow : MonoBehaviour
{
    [SerializeField] Button exitButton;
    [SerializeField] Button newGameButton; 
    public void OnButtonExit()
    {
        NetworkClient.localPlayer.GetComponent<PlayerBehaviour>().ExitGame();
        DeactivateButtons();
    }
    public void OnButtonNewGame()
    {
        NetworkClient.localPlayer.GetComponent<PlayerBehaviour>().ResetGame();
        DeactivateButtons();
    }
    public void DeactivateButtons()
    {
        exitButton.interactable = false;
        newGameButton.interactable = false;
    }
}
