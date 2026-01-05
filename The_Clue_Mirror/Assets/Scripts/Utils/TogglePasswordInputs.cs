using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class TogglePasswordInputs : MonoBehaviour
{
    [SerializeField] private TMP_InputField _inputField;
    private bool _isShown = false;

    public void TogglePasswordVisibility()
    {
        
        if(_isShown)
        {
            _isShown = false;
            _inputField.contentType = TMP_InputField.ContentType.Password;
            return;
        }
        _isShown = true;
        _inputField.contentType = TMP_InputField.ContentType.Standard;
        _inputField.lineType = TMP_InputField.LineType.MultiLineNewline;

    }
    private void OnValidate()
    {
        if(TryGetComponent<TMP_InputField>(out var tMP_InputField) == true)
            _inputField = tMP_InputField;

    }
}
