using System;
using UnityEngine;
[Serializable]
public class FadeInFadeOut : IState, IStateUnityMessages
{
    public float FadeSpeed = 0.5f;
    private bool _isActive = false;
    private float _timeElapsed = 0f;
    private UIFader _uIFader;
    private GameObject _gameObject;
    public void InitializeObject(GameObject gameObject, UIFader uIFader)
    {
        _gameObject = gameObject;
        _uIFader = uIFader;
    }
    public void OnDisable()
    {
        _isActive = false;
    }

    public void OnEnable()
    {
        _isActive = true;
    }

    public void OnEnter()
    {
        
    }

    public void OnExit()
    {
        
    }

    public void OnStart()
    {
        
    }

    public void Tick()
    {
        if (_isActive == false)
        {
            return;
        }
        _timeElapsed += Time.deltaTime;
        float _alphaValue = Mathf.Abs(Mathf.Sin(_timeElapsed * FadeSpeed * Mathf.PI * 2));
        _uIFader.SetAlphaValueToUIComponent(_alphaValue);
    }
}
