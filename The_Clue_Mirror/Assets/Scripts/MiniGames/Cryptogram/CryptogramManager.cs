using System;
using System.Collections;
using System.Collections.Generic;

using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Mirror;
using Random = UnityEngine.Random;

public class CryptogramManager : MonoBehaviour
{
    [Header("GamePlay")]
    [SerializeField] private List<GameObject> storiesGameObjects = new List<GameObject>();

    [SerializeField] private List<Story> storiesInfo = new List<Story>();
    
    [Header("MiniGameUi")]

    [SerializeField] private GameObject miniGame = null;

    [SerializeField] private GameObject taskCom = null;

    [SerializeField] private GameObject error = null;

    
    [SerializeField] private int totalCountOfStories;

    private int _trueChose = 0;
    
    private int _storyNumber = 0;

    private int _id = 0;
    
    private string _letter = "";

    private bool _canInputNewLetter = false;


    private void Start()
    {
        _storyNumber = Random.Range(0,_storyNumber);
        
        storiesGameObjects[_storyNumber].SetActive(true);
    }

    public void InputNewLetter( string letter)
    {
        if (!_canInputNewLetter)
        {
            error.SetActive(true);
            return;
        }
        
        _letter = letter;
        
        
        
        Debug.Log("Button : " + storiesInfo[_storyNumber].buttons[_id]);
        
        CheckLetter();
    }
    
    public void InputLetterId( int id)
    {
        _canInputNewLetter = true;
        
        error.SetActive(false);

        foreach (var button in storiesInfo[_storyNumber].buttons)
        {
            button.GetComponent<Image>()
                .color = Color.gray;
            
            button.GetComponent<RectTransform>().sizeDelta = new Vector2(40, 7);
        }
        
        
        storiesInfo[_storyNumber].buttons[_id].GetComponent<Image>()
            .color = Color.cyan;
        
        storiesInfo[_storyNumber].buttons[_id].GetComponent<RectTransform>().sizeDelta = new Vector2(40, 14);


        _id = id;
    }

    private void CheckLetter()
    {
        
        if (_letter == storiesInfo[_storyNumber].trueLetter[_id])
        {
            for (int i = 0; i < storiesInfo[_storyNumber].trueLetter.Count; i++)
            {
                if (_letter == storiesInfo[_storyNumber].trueLetter[i])
                {
                    storiesInfo[_storyNumber].letterShow[i].text = _letter;
                    storiesInfo[_storyNumber].letterShow[i].color = Color.green;
                    storiesInfo[_storyNumber].buttons[i].interactable = false;
                    storiesInfo[_storyNumber].buttons[i].GetComponent<Image>()
                        .enabled = false;
                }
            }

            _canInputNewLetter = false;

            _trueChose++;

            
            CheckGameIsDone();
        }
        else
        {
            storiesInfo[_storyNumber].letterShow[_id].text = _letter;
            storiesInfo[_storyNumber].letterShow[_id].color = Color.red;
        }
        
    }

    private void CheckGameIsDone()
    {
        if (_trueChose == storiesInfo[_storyNumber].numberOfVague)
        {
            Win();
        }
    }

    private void Win()
    {
        taskCom.SetActive(true);
        NetworkClient.localPlayer.gameObject.GetComponent<TaskHandlerBehaviour>().TaskDone();
        NetworkClient.localPlayer.gameObject.GetComponent<CharacterUIHandler>().taskButton.interactable = false;
        Invoke(nameof(CloseMiniGame), 3f);
    }

    public void CloseMiniGame()
    {
        Destroy(miniGame);
    }
    
}


