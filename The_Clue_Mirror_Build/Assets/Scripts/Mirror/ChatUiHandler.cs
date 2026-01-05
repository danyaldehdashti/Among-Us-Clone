using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ChatUiHandler : MonoBehaviour
{

    [Header("Dependency Prefab")]
    [SerializeField] private GameObject chatPlatePrefab;
    [SerializeField] private GameObject myChatPlatePrefab;
    [Header("Dependencies")]
    public TMP_InputField chatMessageTMP;
    public InputField chatMessage;
    public Text chatHistory;
    public Scrollbar scrollbar;
    [Header("Insert The Content")]
    [Tooltip("Where The Chatplate Will be placed")]
    [SerializeField] GameObject content;

    public void Awake()
    {
        ChatBehaviour.OnMessage += OnPlayerMessage;
    }
    private void OnDestroy()
    {
        ChatBehaviour.OnMessage -= OnPlayerMessage;
    }
    void OnPlayerMessage(NameHandlerBehaviour player, string message, int characterCode)
    {

        AppendMessage(message, player, characterCode);
    }

    // Called by UI element SendButton.OnClick
    public void OnSend()
    {
        if (chatMessageTMP.text.Trim() == "") return;

        if (NetworkClient.connection.identity.GetComponent<DeathBehaviour>().IsDead) return;
        // get our player
        var myChatHandler = NetworkClient.connection.identity.GetComponent<ChatBehaviour>();

        // send a message
        myChatHandler.SendChatMessage(chatMessageTMP.text.Trim());

        chatMessageTMP.text = "";
    }

    internal void AppendMessage(string message, NameHandlerBehaviour player, int characterCode)
    {
        StartCoroutine(AppendAndScroll(message, player, characterCode));
    }

    IEnumerator AppendAndScroll(string message, NameHandlerBehaviour player, int characterCode)
    {
        string playerName = player.isLocalPlayer ?
                $"<color=red>{player.PlayerName}: </color> " :
                $"<color=blue>{player.PlayerName}: </color> ";
        var instantiatedChatPlate = player.isLocalPlayer ?
             Instantiate(myChatPlatePrefab, content.transform):
            Instantiate(chatPlatePrefab, content.transform);

        instantiatedChatPlate.GetComponent<ChatPlate>().InitializeChatMessage(playerName, message, characterCode);
        // it takes 2 frames for the UI to update ?!?!
        yield return null;
        yield return null;

        // slam the scrollbar down
        scrollbar.value = 0;
    }

}
