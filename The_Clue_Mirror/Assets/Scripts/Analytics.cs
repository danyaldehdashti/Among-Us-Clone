using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using GameAnalyticsSDK;

public class Analytics : MonoBehaviour
{
    private bool inGame = false;
    private bool gameEnded = false;
    private float startTimeTracker = 0;
    public static Analytics Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else if (Instance != this)
        {
            Debug.Log("Instance already exists, destroying object!");
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        GameAnalytics.Initialize();
        
    }

    //public void SetCustomID(string id) => GameAnalytics.SetCustomId(id);

    #region Build
    public void FivePlayerMapStarted()
    {
        //GameAnalytics.NewDesignEvent(Constants.FIVE_PLAYER_CLASSIC_STARTED);
    }

    public void TenPlayerMapStarted()
    {
        //GameAnalytics.NewDesignEvent(Constants.TEN_PLAYER_CLASSIC_STARTED);
    }
    #endregion

    public void SignUpEvent()
    {
        //GameAnalytics.NewDesignEvent(Constants.SIGNUP_EVENT);
    }

    public void SignInEvent()
    {
        //GameAnalytics.NewDesignEvent(Constants.LOGIN_EVENT);
    }

    public void HostPrivateEvent()
    {
        //GameAnalytics.NewDesignEvent(Constants.HOST_PRIVATE);
    }

    public void HostPublicEvent()
    {
        //GameAnalytics.NewDesignEvent(Constants.HOST_PUBLIC);
    }

    public void TransportException(Exception exception)
    {
        //GameAnalytics.NewErrorEvent(GAErrorSeverity.Error, exception.ToString());
    }

    public void StartGameEvent()
    {
        //GameAnalytics.NewDesignEvent(Constants.IN_GAME);
        startTimeTracker = Time.time;
        inGame = true;
    }

    public void EndGame()
    {
        float timeOfGame = Time.time - startTimeTracker;
        inGame = false;
        gameEnded = true;
        //GameAnalytics.NewDesignEvent(Constants.COMPLETE_GAME, timeOfGame);
    }

    public void ClientLeft()
    {
        if (!inGame)
            return;
        if (gameEnded)
            return;
        if(!gameEnded)
        {
            float timeOfGame = Time.time - startTimeTracker;
            //GameAnalytics.NewDesignEvent(Constants.LEFT_GAME, timeOfGame);
        }


    }
}
