using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CleaningManager : MonoBehaviour
{
    [Header("Dependency")]
    
    [SerializeField] private List<Stain> stains;

    [SerializeField] private GameObject taskDone;

    [SerializeField] private GameObject miniGame;


    private int _numberOStain;

    private void Start()
    {
        _numberOStain = stains.Count;
    }

    public void CheckGameIsDone()
    {
        int cleanNumber = 0;

        foreach (var satin in stains)
        {
            if (satin.isCleaned)
            {
                cleanNumber++;
            }
        }
        
        Debug.Log("number In For : " + cleanNumber );
        Debug.Log("number Of Count : " + _numberOStain);

        if (cleanNumber == _numberOStain)
        {
            taskDone.SetActive(true);
        }
    }

    public void ExitMiniGame()
    {
        Destroy(miniGame);
    }
}
