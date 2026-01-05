using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndGameAnimationHandler : MonoBehaviour
{
    [Header("Dependency")]
    [SerializeField] private GameObject murderersWin;
    [SerializeField] private GameObject detectivesWin;

    public void GetEndGameResult(GameResultDNTO gameResult)
    {
        GameObject endGameMessage = gameResult.haveMurderersWon ? murderersWin : detectivesWin;
        endGameMessage.SetActive(true);
        endGameMessage.GetComponent<IEndGameWindow>().
        SetMurdererCharacterCodes(gameResult.firstMurdererCharacterCode,
                                gameResult.secondMurdererCharacterCode);
    }

}
