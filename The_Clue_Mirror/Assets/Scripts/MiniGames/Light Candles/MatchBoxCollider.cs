using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class MatchBoxCollider : MonoBehaviour
{
    private enum ColliderName
    {
        One,
        Two
    };


    [Header("Dependency")]

    [SerializeField] private ColliderName name;


    [SerializeField] private MatchBox matchBox;
    
    
    
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.GetComponent<Match>())
        {
            if (name == ColliderName.One)
            {
                matchBox.GetMatches(col.GetComponent<Match>());
                matchBox.GetOnBoxValue(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<Match>())
        {
            if (name == ColliderName.Two)
            {
                matchBox.GetOnBoxValue(false);
            }
        }
    }
}
