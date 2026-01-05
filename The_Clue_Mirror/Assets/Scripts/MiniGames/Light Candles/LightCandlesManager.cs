using Mirror;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightCandlesManager : MonoBehaviour
{
    //Har kodoom e ina ke hatman baayad tooye inspector set beshan ro header dependency bezaar
    [SerializeField] private GameObject taskDone;

    [SerializeField] private GameObject miniGame;

    //in field Pointlesse, List ro ke serialize kardi che pointi dare in yeki ke hatman serialize koni?
    [SerializeField] private int numberOfCandle;


    [SerializeField] private List<Candle> candlesList;


    private int _numberOfCandleOnFire = 0;

    public void CheckGameInDone()
    {
        int done = 0;

        foreach (var candle in candlesList)
        {
            if (candle.onFire)
            {
                done++;
            }
        }

        if (done == numberOfCandle)
        {
            taskDone.SetActive(true);
            NetworkClient.localPlayer.gameObject.GetComponent<TaskHandlerBehaviour>().FixTheLightDone();
            NetworkClient.localPlayer.gameObject.GetComponent<CharacterUIHandler>().DeactivateFixLightButton();
            Invoke(nameof(ExitMiniGame), 3f);
        }
    }


    public void ExitMiniGame()
    {
        Destroy(miniGame);
        NetworkClient.localPlayer.gameObject.GetComponent<CharacterUIHandler>().ActivateCanvas();
    }
}
