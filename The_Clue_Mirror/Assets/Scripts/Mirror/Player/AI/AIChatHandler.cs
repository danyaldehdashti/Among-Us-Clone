using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIChatHandler : ChatBehaviour
{
    public override void SendChatMessage(string message)
    {
        if (myDeath.IsDead) return;
        if (message.Trim() != "")
            RpcReceive(message.Trim(), myCharacterHandler.CharacterCode);
    }
}

