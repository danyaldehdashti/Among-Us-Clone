using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stain : MonoBehaviour
{
    [Header("Dependency ")]

    [SerializeField] private float applyTpCleanTime;

    [SerializeField] private CleaningManager cleaningManager;


    public bool isCleaned = false;
    

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.GetComponent<Napkin>())
        {
            StartCoroutine(Clean());
        }
    }

    IEnumerator Clean()
    {
        yield return new WaitForSeconds(applyTpCleanTime);
        
        isCleaned = true;
        
        cleaningManager.CheckGameIsDone();

        gameObject.GetComponent<SpriteRenderer>().enabled = false;
    }
}
