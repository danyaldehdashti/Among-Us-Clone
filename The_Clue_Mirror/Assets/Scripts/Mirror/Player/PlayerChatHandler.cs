using Mirror;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerChatHandler : ChatBehaviour
{

    public override void SendChatMessage(string message) => CmdSendMessage(message);
    [Command]
    public void CmdSendMessage(string message)
    {
        if (myDeath.IsDead) return;
        if (ChatLogger.instance != null) ChatLogger.instance?.LogChat(myPlayerNameHandler.PlayerName + "  " + message);

        if (message.Trim() != "")
            RpcReceive(message.Trim(), myCharacterHandler.CharacterCode);
    }

    


}
