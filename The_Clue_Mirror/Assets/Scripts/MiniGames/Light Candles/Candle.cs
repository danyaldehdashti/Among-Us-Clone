using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//CandleS? class hamishe singular e
public class Candle : MonoBehaviour
{
    //Dependency 
    [SerializeField] private GameObject fireEffect;

    [SerializeField] private GameObject spawnPointFireEffect;


    [SerializeField] private LightCandlesManager lightCandlesManager;

    //bool vaghti ta'rif mikone esmesh soalie, isOnfire
    public bool onFire = false;


    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.GetComponent<Match>().isOnFire)
        {
            var fire = Instantiate(fireEffect, gameObject.transform, true);

            fire.transform.position = spawnPointFireEffect.transform.position;

            onFire = true;
            
            lightCandlesManager.CheckGameInDone();
        }
    }
}
