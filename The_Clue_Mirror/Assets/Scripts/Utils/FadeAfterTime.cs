using System;
using UnityEngine;

[Serializable]
public class FadeAfterTime : IState
{
    public float TimeBeforeFading = 5f;
    public float FadingDuration = 1f;
    private bool _isFading = false;
    private bool _isStayingBeforeFading = true;
    private float _timeBeforeFadeCounter = 0f;
    private float _fadingTimer = 0f;

    private UIFader _uIFader;
    private GameObject _gameObject;
    public void InitializeObject(GameObject gameObject,UIFader uIFader)
    {
        _gameObject = gameObject;
        _uIFader = uIFader;
    }




    public void OnEnter()
    {

    }

    public void OnExit()
    {
        
    }

    public void Tick()
    {
        if (_isFading != true)
            return;
        if (_isStayingBeforeFading == true)
        {
            _timeBeforeFadeCounter += Time.deltaTime;
            if (_timeBeforeFadeCounter < TimeBeforeFading)
                return;
            _isStayingBeforeFading = false;
        }
        float alphaValue = Mathf.Lerp(1f, 0f, _fadingTimer / FadingDuration);
        _uIFader.SetAlphaValueToUIComponent(alphaValue);


        _fadingTimer += Time.deltaTime;
        if (_fadingTimer >= FadingDuration)
        {
            _isFading = false;
            _gameObject.SetActive(false);
        }
    }


    public void OnStart()
    {
        _gameObject.SetActive(true);
        _isFading = true;
        _isStayingBeforeFading = true;
        _fadingTimer = 0f;
        _timeBeforeFadeCounter = 0f;
        _uIFader.SetAlphaValuesToOne();
    }

    public void OnEnable()
    {

    }

    public void OnDisable()
    {

    }
}
