using System;
using System.Collections;
using System.Collections.Generic;
using Script.Danyal.MiniGames.Puzzle;
using UnityEngine;

public class PuzzleMoveMent : MonoBehaviour
{
    public GameObject correctFrom = null;

    private bool _isMoving = false;

    private bool _finish = false;

    private float _startPosX = 0f;

    private float _startPosY = 0f;

    private PuzzleManager _puzzleManager = null;

    private Vector3 _resetPosition;
    
    void Start()
    {
        _resetPosition = this.transform.localPosition;
        _puzzleManager = FindObjectOfType<PuzzleManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!_finish)
        {
            if (_isMoving)
            {
                Vector3 mousePos;

                mousePos = Input.mousePosition;
                mousePos = Camera.main.ScreenToWorldPoint(mousePos);

                this.gameObject.transform.position = new Vector3(mousePos.x - _startPosX, mousePos.y - _startPosY,
                    this.gameObject.transform.position.z);

            }  
        }
    }

    private void OnMouseDown()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos;

            mousePos = Input.mousePosition;
            mousePos = Camera.main.ScreenToWorldPoint(mousePos);

            _startPosX = mousePos.x - this.transform.position.x;
            _startPosY = mousePos.y - this.transform.position.y;


            _isMoving = true;
        }
    }

    private void OnMouseUp()
    {
        _isMoving = false;

        if (Mathf.Abs(this.transform.position.x - correctFrom.transform.position.x) <= 0.5f &&
            Mathf.Abs(this.transform.position.y - correctFrom.transform.position.y) <= 0.5f)
        {
            this.transform.position = new Vector3(correctFrom.transform.position.x,
                correctFrom.transform.position.y, correctFrom.transform.position.z);
            _finish = true;
            _puzzleManager.FinishPieces();
        }
        else
        {
            this.transform.localPosition = new Vector3(_resetPosition.x, _resetPosition.y, _resetPosition.z);
        }
    }
}
