using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NameSetter : MonoBehaviour
{
    [SerializeField] InputField inputField;


    public void ChangeName()
    {
        PlayerPrefs.SetString("Name", inputField.text);
    }
}
