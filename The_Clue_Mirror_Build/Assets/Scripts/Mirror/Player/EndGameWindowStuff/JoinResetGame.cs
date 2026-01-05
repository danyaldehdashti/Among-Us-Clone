using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class JoinResetGame : MonoBehaviour
{
    [SerializeField] Button exitGame;
    [SerializeField] Button joinGame;
    [SerializeField] GameObject waitingNotice;
    [SerializeField] GameObject startingNotice;
    private Coroutine exitGameCoroutine;
    [SerializeField] float exitGameAfterResetRequest = 10f;
    private void Start()
    {
        exitGameCoroutine = StartCoroutine(ExitGameEnumerator());
        SceneManager.sceneLoaded += OnLoadNewScene;
    }
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnLoadNewScene;
    }
    public void OnButtonJoinResetGame()
    {
        StopCoroutine(exitGameCoroutine);
        waitingNotice.SetActive(true);
        startingNotice.SetActive(false);
        DeactivateButtons();
    }
    public void OnButtonExitGame()
    {
        StopCoroutine(exitGameCoroutine);
        NetworkClient.localPlayer.GetComponent<PlayerBehaviour>().ExitGame();
        DeactivateButtons();
    }
    IEnumerator ExitGameEnumerator()
    {
        float timePassed = 0;
        while (timePassed <= exitGameAfterResetRequest)
        {
            timePassed += Time.deltaTime;
            yield return null;
        }
        NetworkClient.localPlayer.GetComponent<PlayerBehaviour>().ExitGame();
    }
    public void DeactivateButtons()
    {
        exitGame.interactable = false;
        joinGame.interactable = false;
    }

    private void OnLoadNewScene(Scene arg0, LoadSceneMode arg1)
    {
        SceneEnum sceneEnum = SceneChecker.CheckSceneType(arg0.name);
        if(sceneEnum == SceneEnum.lobbyClassic)
        {
            StartCoroutine(WaitForNetworkClient());
        }

    }
    IEnumerator WaitForNetworkClient()
    {
        while (true)
        {
            if (NetworkClient.localPlayer.GetComponent<PlayerBehaviour>()) break;
            yield return null;

        }
        NetworkClient.localPlayer.GetComponent<LobbyHandler>().InitializeLobbyUI();
        Destroy(gameObject);
    }
}
