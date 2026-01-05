using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
public class KillServerManager : BuildBehaviour
{
    

    [SerializeField] private float _timeToKill = 20f;
    [SerializeField] private float _timeToKillNoOneJoined = 60f;
    private float _remainingTimeToKillForEmptyServer = 0;
    private float _remainingTimeToKill = 0;
    

    public void Update()
    {
        bool isServerRunning = ((MyNetworkManager)NetworkManager.singleton).isNetworkActive;
        if (!isServerRunning)
        {
            _remainingTimeToKill += Time.deltaTime;
        }
        if (_remainingTimeToKill >= _timeToKill)
        {
            BuildSend.GameEnded();
            Application.Quit();
        }
        int numberOfPlayers = ((MyNetworkManager)NetworkManager.singleton).InGameIDtoConnections.Count;
        if(numberOfPlayers <= 0)
        {
            _remainingTimeToKillForEmptyServer += Time.deltaTime;
        }
        if(_remainingTimeToKillForEmptyServer >= _timeToKillNoOneJoined)
        {
            BuildSend.GameEnded();
            Application.Quit();
        }
    }
}
