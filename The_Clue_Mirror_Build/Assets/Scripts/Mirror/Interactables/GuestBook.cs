using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuestBook : NetworkBehaviour, IInteractable
{
    public static List<GuestBook> allGuestBooks = new List<GuestBook>();
    public  SyncList<GuestBookInfo> _guestBookInfos = new SyncList<GuestBookInfo>();
    [Header("Dependency Prefab")]
    [SerializeField] private GameObject guestBookInMapPrefab;
    private MiniIconInMap myGuestBook = null;

    
    public override void OnStartClient()
    {
        base.OnStartClient();
        var localPlayerHandler = NetworkClient.localPlayer.GetComponent<PlayerBehaviour>();
        if (!localPlayerHandler.isLocalPlayer)
            return;
        myGuestBook = Instantiate(guestBookInMapPrefab).GetComponent<MiniIconInMap>();
        myGuestBook.transform.position = transform.position;

    }
    [Server]
    public void InitializeGuestBook( SyncList<GuestBookInfo> guestBookInfos)
    {
        _guestBookInfos.Clear();
        foreach (var guestBookInfo in guestBookInfos)
        {
            _guestBookInfos.Add(guestBookInfo);
        }
    } 

    public void ActivateCorrespondingUIButton(CharacterUIHandler characterUIHandler, PlayerBehaviour playerHandler)
    {
        characterUIHandler.ActivateGuestBookButton();
        Debug.Log($"Info In GuestBook {_guestBookInfos.Count}");
        playerHandler.gameObject.GetComponent<TaskHandlerBehaviour>().RetrievedGuestBookInfos = new List<GuestBookInfo>(_guestBookInfos); 
        if (!playerHandler.isLocalPlayer) return;
        if (myGuestBook == null) return;
        myGuestBook.ActivateHighlight();
    }
    public void DeactivateCorrespondingUIButton(CharacterUIHandler characterUIHandler, PlayerBehaviour playerHandler)
    {
        characterUIHandler.DeactivateGuestBookButton();
        playerHandler.gameObject.GetComponent<TaskHandlerBehaviour>().RetrievedGuestBookInfos = new List<GuestBookInfo>();
        if (!playerHandler.isLocalPlayer) return;
        if (myGuestBook == null) return;
        myGuestBook.DeactivateHighlight();
    }
    private void Awake() => allGuestBooks.Add(this);
    private void OnDestroy() => allGuestBooks.Remove(this);
}
