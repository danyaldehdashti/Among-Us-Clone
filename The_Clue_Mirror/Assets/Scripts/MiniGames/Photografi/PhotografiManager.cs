using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PhotografiManager : MonoBehaviour
{
    [SerializeField] private int NumberOfPhotos;
    private int _photoChoseRandom;
    private int _photoSelected;

    [SerializeField] private Text _photoChoseRandomText;

    private void Start()
    {
        CreateGame();
    }

    public void CreateGame()
    {
        _photoChoseRandom = Random.Range(0,NumberOfPhotos);
        _photoChoseRandomText.text = _photoChoseRandom.ToString();
    }


    public void InputNewPhoto(int newPhoto)
    {
        _photoSelected = newPhoto;
        WinSystem();
    }

    private void WinSystem()
    {
        if (_photoChoseRandom == _photoSelected)
            Debug.Log("Win Game");
    }
}
