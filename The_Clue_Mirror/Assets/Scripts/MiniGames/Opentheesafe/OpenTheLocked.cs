  using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Mirror;
public class OpenTheLocked : MonoBehaviour
{
    [SerializeField] private Slider  lucksSlider;

    [SerializeField] private GameObject miniGame;

    [SerializeField] private GameObject [] domainSpecifier;
    [SerializeField] private GameObject[] levelComplite;
    [SerializeField] private GameObject[] lastLevels;
    [SerializeField] private GameObject taskComplite;

    [SerializeField] private float domainOpening, domainClosure;
    [SerializeField] private float speed;
    private float _handleOfSliders;

    private int _onLockedLocked;

    private void Start()
    {
        _onLockedLocked = 1;
        CheckLevel();
    }

    private void MovementLucked()
    {
        _handleOfSliders += speed * Time.deltaTime;
        lucksSlider.value = Mathf.PingPong(_handleOfSliders, lucksSlider.maxValue);
    }

    private void CheckLevel()
    {
        switch (_onLockedLocked)
        {
            case 1:
                domainOpening = 0.30f;
                domainClosure = 0.50f;
                domainSpecifier[0].SetActive(true);
                domainSpecifier[1].SetActive(false);
                domainSpecifier[2].SetActive(false);
                break;

            case 2:
                domainOpening = 0.70f;
                domainClosure = 0.90f;
                domainSpecifier[0].SetActive(false);
                domainSpecifier[1].SetActive(true);
                domainSpecifier[2].SetActive(false);
                break;

            case 3:
                domainOpening = 0.10f;
                domainClosure = 0.30f;
                domainSpecifier[0].SetActive(false);
                domainSpecifier[1].SetActive(false);
                domainSpecifier[2].SetActive(true);
                break;
        }

    }

    public void InputKey()
    {
        if( lucksSlider.value > domainOpening && lucksSlider.value < domainClosure)
        {
            CheckLevel();
            levelComplite[_onLockedLocked - 1].SetActive(true);
            lastLevels[_onLockedLocked - 1].SetActive(false);
            _onLockedLocked++;
            WinSystem();
        }
    }

    private void WinSystem()
    {
        if (_onLockedLocked == 4)
        {

            taskComplite.SetActive(true);

            NetworkClient.localPlayer.gameObject.GetComponent<TaskHandlerBehaviour>().TaskDone();
            NetworkClient.localPlayer.gameObject.GetComponent<CharacterUIHandler>().taskButton.interactable = false;
            Invoke(nameof(CloseMiniGame), 3f);
        }

    }

    private void Update()
    {
        MovementLucked();
    }
    public void CloseMiniGame()
    {
        Destroy(miniGame);
    }
}
