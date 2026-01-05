using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MatchesBox : MonoBehaviour
{
    private Match _matches;


    private bool _onBox = false;
    

    private float _timer;

    [SerializeField] private float openingDomain;
    
    [SerializeField] private float closingDomain;

    
    
    
    public void GetMatches(Match m)
    {
        _matches = m;
    }

    public void GetOnBoxValue( bool state)
    {
        _onBox = state;
    }

    private void Update()
    {
        if (_onBox)
        {
            if (_matches.isOnFire)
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
            _matches.Fire();
        }
    }
}
