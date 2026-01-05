using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeathUI : MonoBehaviour
{
    [SerializeField] private List<Sprite> _characterSprites = new List<Sprite>();
    [SerializeField] private Image murdererImage;

    public void SetMurdererImage(int murdererCharacterCode) => murdererImage.sprite = _characterSprites[murdererCharacterCode];


}
