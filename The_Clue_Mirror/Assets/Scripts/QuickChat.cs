using Mirror;
using TMPro;
using UnityEngine;

public class QuickChat : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] public TMP_Text textChat;

    private PlayerChatHandler _myChatHandler = null; 

    public void OnButtonSetTextMessage(string quickChatMessage) => textChat.text = quickChatMessage;
    public void OnButtonSend()
    {
        if (textChat.text.Trim() == "") return;
        if (NetworkClient.connection.identity.GetComponent<PlayerDeath>().IsDead) return;
        if(_myChatHandler == null) _myChatHandler = NetworkClient.connection.identity.GetComponent<PlayerChatHandler>();
        _myChatHandler.CmdSendMessage(textChat.text.Trim());

        textChat.text = "";
    }
}