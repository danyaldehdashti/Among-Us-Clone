using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuestBookManager : NetworkBehaviour
{
    public SyncList<GuestBookInfo> _guestBookInfos  = new SyncList<GuestBookInfo>();

    public override void OnStartServer()
    {
        base.OnStartServer();
        InitializeGuestBookInfo();

        UpdateList();
    }

    private void UpdateList()
    {
        for (int i = 0; i < GuestBook.allGuestBooks.Count; i++)
        {
            GuestBook.allGuestBooks[i].InitializeGuestBook(_guestBookInfos);
        }
    }

    public void InitializeGuestBookInfo()
    {
        var playerHandlers = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects;
        foreach (var player in playerHandlers)
        {
            var componentManager = player.Value.GetComponent<ComponentManager>();
            var playerHandler = componentManager.playerHandler;
            var characterHandler = componentManager.characterHandler;
            var death = componentManager.death;
            var guestBookInfo = new GuestBookInfo
            {
                isDead = death.IsDead,
                characterCode = characterHandler.CharacterCode,
                inGameId = playerHandler.InGameID
            };
            _guestBookInfos.Add(guestBookInfo);

        }
    }
    public void KillPlayerInGuestBook(int playerID)
    {
        for (int j = 0; j < _guestBookInfos.Count; j++)
        {
            if (_guestBookInfos[j].inGameId == playerID)
            {
                var newGuestBookInfo = new GuestBookInfo();
                newGuestBookInfo.inGameId = playerID;
                newGuestBookInfo.isDead = true;
                newGuestBookInfo.characterCode = _guestBookInfos[j].characterCode;

                _guestBookInfos[j] = newGuestBookInfo;
                UpdateList();
                return;
            }
        }
    }
    public void RemovePlayerInGuestBook(int playerID)
    {
        for (int i = 0; i < _guestBookInfos.Count; i++)
        {
            if (_guestBookInfos[i].inGameId == playerID)
            {
                _guestBookInfos.RemoveAt(i);
                UpdateList();
                return;
            }
        }
    }
}
