using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MatchBox : MonoBehaviour
{
    private Match _match;


    private bool _isOnBox = false;
    

    private float _timer;

    [SerializeField] private float openingDomain;
    
    [SerializeField] private float closingDomain;

    
    
    
    public void GetMatches(Match m)
    {
        _match = m;
    }

    public void GetOnBoxValue( bool state)
    {
        _isOnBox = state;
    }

    private void Update()
    {
        if (_isOnBox)
        {
            if (_match.isOnFire)
            {
                return;
            }
            _timer += Time.deltaTime;
        }
        else
        {
            CheckLightMatches();
            _timer = 0;
        }
    }

    void CheckLightMatches()
    {
        if (_timer > openingDomain && _timer < closingDomain)
        {
            _match.Fire();
        }
    }
}
