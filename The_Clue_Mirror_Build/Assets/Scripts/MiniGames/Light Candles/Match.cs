using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//singular
public class Match : MonoBehaviour
{
    //Dependency
    [SerializeField] private GameObject fireEffect;

    [SerializeField] private GameObject spawnPointFireEffect;
    //soali boodane bool
    public bool isOnFire;

    private bool _isMoving = false;
    
    //private void OnMouseDrag()
    //{
    //    gameObject.transform.position = GetMousePos();
    //}
    private void OnMouseDown()
    {
        _isMoving = true;
    }
    private void OnMouseUp()
    {
        _isMoving = false;
    }
    private void Update()
    {
        if(_isMoving)
        {
            transform.position = GetMousePos();
        }
    }
    public void Fire()
    {
        isOnFire = true;

        var fire = Instantiate(fireEffect, gameObject.transform, true);

        fire.transform.position = spawnPointFireEffect.transform.position;
    }

    Vector3 GetMousePos()
    {
        var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        mousePos.z = 0;

        return mousePos;
    }
}
