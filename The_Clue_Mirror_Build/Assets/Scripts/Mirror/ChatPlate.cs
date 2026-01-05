using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatPlate : MonoBehaviour
{
    [Header("Dependency Character Sprites")]
    [SerializeField] private List<Sprite> characterSprites = new List<Sprite>();

    [Header("Dependencies")]
    [SerializeField] private Image characterImage;
    [SerializeField] private TMP_Text chatSenderText;
    [SerializeField] private TMP_Text chatMessageText;

    public void InitializeChatMessage(string chatSender,string chatMessage,int characterCode)
    {
        Debug.Log($"character Code Is {characterCode}");
        characterImage.sprite = characterSprites[characterCode];
        chatSenderText.text = chatSender;
        chatMessageText.text = chatMessage;
    }
}
