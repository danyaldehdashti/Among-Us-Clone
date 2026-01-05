using Mirror;
using System.Collections;
using System.Collections.Generic;
using The_Clue;
using UnityEngine;
public struct GameResultDNTO
{
    public int firstMurdererCharacterCode;
    public int secondMurdererCharacterCode;
    public bool haveMurderersWon;
}
public class WinChecker : NetworkBehaviour
{
    [Header("Dependency")]
    [SerializeField] GameManager gameManager;
    [SerializeField] TaskManager taskManager;
    [SerializeField] float endGameDelay = 20f;
    private Coroutine endGameCoroutine;



    public void StopEndGameCall()
    {
        StopCoroutine(endGameCoroutine);
    }
    public void WinCheck()
    {
        if (gameManager.gameIsDone) return;
        //Win By Tasks
        WinByTasks();

        if (gameManager.gameIsDone)
        {
            endGameCoroutine = StartCoroutine(EndGameEnumerator());
            return;
        }
        WinOrLoseByCountOfPlayersOnEachSide();

        if (gameManager.gameIsDone)
        {
            endGameCoroutine = StartCoroutine(EndGameEnumerator());
            return;
        }

    }
    public void EndGameWithBomb()
    {
        endGameCoroutine = StartCoroutine(EndGameEnumerator());
        return;
    }
    IEnumerator EndGameEnumerator()
    {
        float timePassed = 0;
        while (timePassed <= endGameDelay)
        {
            timePassed += Time.deltaTime;
            yield return null;
        }
        ((MyNetworkManager)NetworkManager.singleton).EndGame();
    }
    private void WinByTasks()
    {
        if (taskManager.tasksDoneCount == taskManager.allTasksCount && taskManager.tasksDoneCount != 0)
        {
            DetectivesWon();
            gameManager.gameIsDone = true;
        }
        return;
    }

    private void DetectivesWon()
    {
        List<int> murdererCharacterCodes = GetCharacterCodesOfMurderers();
        var gameResult = new GameResultDNTO
        {
            firstMurdererCharacterCode = murdererCharacterCodes[0],
            secondMurdererCharacterCode = murdererCharacterCodes.Count == 1 ? -1 : murdererCharacterCodes[1],

            haveMurderersWon = false
        };

        for (int i = 0; i < gameManager.murdererInfos.Count; i++)
        {
            var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[gameManager.murdererInfos[i].murdererID];
            var endGame = playerObject.GetComponent<EndOfGameStatus>();
            endGame.SendGameResult(gameResult);
        }

        for (int i = 0; i < gameManager.detectiveInfos.Count; i++)
        {
            var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[gameManager.detectiveInfos[i].detectiveID];
            var endGame = playerObject.GetComponent<EndOfGameStatus>();
            endGame.SendGameResult(gameResult);
        }
    }

    private void WinOrLoseByCountOfPlayersOnEachSide()
    {
        int countOfMurderers, countOfDetectives;
        CalculateTheCountOfAliveMurderersAndAliveDetectives(out countOfMurderers, out countOfDetectives);

        CheckIfDetectivesAreLowerOrEqualToMurderers(countOfMurderers, countOfDetectives);

        CheckIfNoMurderersAlive(countOfMurderers);
        return;
    }

    private void CalculateTheCountOfAliveMurderersAndAliveDetectives(out int countOfMurderers, out int countOfDetectives)
    {
        countOfMurderers = 0;
        for (int i = 0; i < gameManager.murdererInfos.Count; i++)
        {
            if (gameManager.murdererInfos[i].alive)
                countOfMurderers++;
        }
        countOfDetectives = 0;
        for (int i = 0; i < gameManager.detectiveInfos.Count; i++)
        {
            if (gameManager.detectiveInfos[i].alive)
                countOfDetectives++;
        }
    }

    private void CheckIfDetectivesAreLowerOrEqualToMurderers(int countOfMurderers, int countOfDetectives)
    {
        if (countOfDetectives <= countOfMurderers)
        {
            MurderersWon();
            gameManager.gameIsDone = true;

        }
    }

    private void MurderersWon()
    {
        List<int> murdererCharacterCodes = GetCharacterCodesOfMurderers();
        var gameResult = new GameResultDNTO
        {
            firstMurdererCharacterCode = murdererCharacterCodes[0],
            secondMurdererCharacterCode = murdererCharacterCodes.Count == 1 ? -1 : murdererCharacterCodes[1],
            haveMurderersWon = true
        };
        for (int i = 0; i < gameManager.murdererInfos.Count; i++)
        {
            var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[gameManager.murdererInfos[i].murdererID];
            var endGame = playerObject.GetComponent<EndOfGameStatus>();
            endGame.SendGameResult(gameResult);
        }
        for (int i = 0; i < gameManager.detectiveInfos.Count; i++)
        {
            var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[gameManager.detectiveInfos[i].detectiveID];
            var endGame = playerObject.GetComponent<EndOfGameStatus>();
            endGame.SendGameResult(gameResult);
        }
    }

    private void CheckIfNoMurderersAlive(int countOfMurderers)
    {
        if (countOfMurderers == 0)
        {
            DetectivesWon();
            gameManager.gameIsDone = true;

        }
    }

    private List<int> GetCharacterCodesOfMurderers()
    {
        List<int> characterCodes = new List<int>();
        for (int i = 0; i < gameManager.murdererInfos.Count; i++)
        {
            var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[gameManager.murdererInfos[i].murdererID];
            var characterCodeOfMurderer = playerObject.GetComponent<CharacterHandlerBehaviour>().CharacterCode;
            characterCodes.Add(characterCodeOfMurderer);
        }
        return characterCodes;
    }
}
