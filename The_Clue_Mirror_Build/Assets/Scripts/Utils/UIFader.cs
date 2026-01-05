using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
public enum UIFadeType
{
    FadeAfterTime,
    FadeInFadeOut,
}
public class UIFader : MonoBehaviour, IFader
{
    [SerializeField] private UIFadeType _type = UIFadeType.FadeAfterTime;
    [SerializeField] private FadeAfterTime _fadeAfterTime ;
    [SerializeField] private FadeInFadeOut _fadeInFadeOut;
    private StateMachine _stateMachine = new StateMachine();
    private TMP_Text _textToFade;
    private Image _imageToFade;
    private void Awake()
    {
        
        switch (_type)
        {
            case UIFadeType.FadeAfterTime:
                _stateMachine.SetState(_fadeAfterTime);
                _fadeAfterTime.InitializeObject(gameObject, this);
                break;
            case UIFadeType.FadeInFadeOut:
                _stateMachine.SetState(_fadeInFadeOut);
                _fadeInFadeOut.InitializeObject(gameObject, this);
                break;
            default:
                break;
        }
    }
    public void FadeAfterTime() => _stateMachine.StartState();
    private void OnEnable() => _stateMachine.OnEnable();
    private void OnDisable() => _stateMachine.OnDisable();
    public void SetAlphaValuesToOne()
    {
        if (_textToFade != null)
            _textToFade.alpha = 1f;
        if (_imageToFade != null)
            _imageToFade.color = new Color(_imageToFade.color.r, _imageToFade.color.g, _imageToFade.color.b, 1f);
    }

    public void SetAlphaValueToUIComponent(float alphaValue)
    {
        if(_textToFade != null)
        {
            _textToFade.alpha = alphaValue;
        }
        if(_imageToFade != null)
        {
            _imageToFade.color = new Color(_imageToFade.color.r, _imageToFade.color.g, _imageToFade.color.b, alphaValue);
        }
    }
    private void Update() => _stateMachine.Tick();
    private void OnValidate()
    {
        if (TryGetComponent<TMP_Text>(out var tmpText) == true)
            _textToFade = tmpText;
        if(TryGetComponent<Image>(out var image) == true)
            _imageToFade = image;
    }
}
