using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WaitingForOthersWindow : MonoBehaviour
{
    
    void Start()
    {
        SceneManager.sceneLoaded += OnLoadNewScene;
    }


    private void OnLoadNewScene(Scene arg0, LoadSceneMode arg1)
    {
        SceneEnum sceneEnum = SceneChecker.CheckSceneType(arg0.name);
        if (sceneEnum == SceneEnum.lobbyClassic)
        {
            StartCoroutine(WaitForNetworkClient());
        }
    }
    IEnumerator WaitForNetworkClient()
    {
        while(true)
        {
            if (NetworkClient.localPlayer.GetComponent<PlayerBehaviour>()) break;
            yield return null;

        }
        NetworkClient.localPlayer.GetComponent<LobbyHandler>().InitializeLobbyUI();
        Destroy(gameObject);
    }
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnLoadNewScene;
    }
}
