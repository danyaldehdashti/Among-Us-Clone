using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartingAnimation : MonoBehaviour
{
    [Header("Dependency")]
    [SerializeField] private List<Sprite> characterPortraits;
    [Header("Object Reference Dependency")]
    [SerializeField] private Image characterPortraitImage;

    public void SetCharacterPortrait(int characterCode)
    {
        characterPortraitImage.sprite = characterPortraits[characterCode];
    }

}
