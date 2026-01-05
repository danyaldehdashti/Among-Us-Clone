using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
public class CharacterHandlerBehaviour : NetworkBehaviour
{
    /// <summary>
    /// This Code Represents the character code that is going to be generated with the character
    /// </summary>
    [SyncVar(hook = nameof(CharacterCodeHook))]
    private int characterCode = -1;
    public virtual int CharacterCode
    {
        get => characterCode;
        [Server]
        set => characterCode = value;
    }
    

    [Header("Base Dependency")]

    [SerializeField] protected NameHandlerBehaviour myPlayerNameHandler;
    [SerializeField] protected PlayerBehaviour myPlayerHandler;
    [SerializeField] private Collider2D myCollider;
    [HideInInspector] public GameObject myCharacter;
    [Header("Base Prefab Dependency")]
    [SerializeField] protected List<GameObject> characters = new List<GameObject>();
    [SerializeField] protected List<GameObject> ghosts = new List<GameObject>();
    [SerializeField] protected List<GameObject> corpses = new List<GameObject>();

    public virtual void CharacterCodeHook(int oldCharacterCode, int newCharacterCode)
    {
    }
    public void SetCharacterLayerToAlive()
    {
        gameObject.layer = 7;
        myCharacter.layer = 7;
        myCollider.enabled = true;
    }
   
    public void SetCharacterLayerToGhosts()
    {
        myCollider.enabled = false;
        gameObject.layer = 3;
        //The Ghost Prefabs Must be already Set To Ghosts Layer
        //That's Why I'm Commenting Here
        //myCharacter.layer = 3;

    }
    public virtual void SetMyCharacterLayerAndCharacter() { }
    
    /// <summary>
    /// This Is Being Called On The Server To Sync The Character IN GAME
    /// </summary>
    /// <param name="myCharacter"></param>
    [ClientRpc]
    public virtual void RPCSetMyCharacterLayerAndCharacter(GameObject myCharacter)
    {
        myPlayerNameHandler.SetLayerToPlayers();
        this.myCharacter = myCharacter;
        gameObject.layer = 7;
        //Magic Number Warning
        myCharacter.layer = 7;
    }

    public virtual void SpawnGhostAndDestroyLastCharacter(int characterCode) { }

    public virtual void SpawnAliveCharacterAndDestroyGhost(int characterCode) { }
    
    [ClientRpc]
    public void RPCSetMyCharacter(GameObject myCharacter) => this.myCharacter = myCharacter;

    /// <summary>
    /// This Is Being Called At First When The Character itself is being Spawned
    /// </summary>
    /// <param name="instantiatedCharacter"></param>
   
    public GameObject GetCorpseByIndex(int index) => corpses[index];
    
    private void LateUpdate()
    {
        if (hasAuthority) return;
        if (myCharacter == null) return;
        myCharacter.transform.localPosition = Vector3.zero;
    }
}
