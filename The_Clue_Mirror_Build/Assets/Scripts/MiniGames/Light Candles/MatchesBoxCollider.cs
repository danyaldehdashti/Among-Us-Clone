using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class MatchesBoxCollider : MonoBehaviour
{
    private enum ColliderName
    {
        One,
        Two
    };



    [SerializeField] private ColliderName name;


    [SerializeField] private MatchesBox matchesBox;
    
    
    
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.GetComponent<Match>())
        {
            if (name == ColliderName.One)
            {
                matchesBox.GetMatches(col.GetComponent<Match>());
                matchesBox.GetOnBoxValue(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<Match>())
        {
            if (name == ColliderName.Two)
            {
                matchesBox.GetOnBoxValue(false);
            }
        }
    }
}
