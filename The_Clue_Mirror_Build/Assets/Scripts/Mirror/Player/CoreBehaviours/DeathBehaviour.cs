using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathBehaviour : NetworkBehaviour
{
    [SerializeField]
    [SyncVar(hook = nameof(DieHook))]
    private bool isDead = false;
    public virtual bool IsDead
    {
        get => isDead;
        [Server]
        set => isDead = value;
    }

    [SyncVar(hook = nameof(KickedByVoteHook))]
    private bool kickedByVote = false;
    public virtual bool KickedByVote
    {
        get => kickedByVote;
        [Server]
        set => kickedByVote = value;
    }


    [Header("Base Dependencies")]
    [SerializeField] protected CharacterHandlerBehaviour myCharacterHandler;
    [SerializeField] protected NameHandlerBehaviour myPlayerNameHandler;
    public virtual void DieHook(bool oldValue, bool newValue)
    {
    }
    public virtual void KickedByVoteHook(bool oldValue, bool newValue)
    {
    }
  
    /// <summary>
    /// This Is Called So That If The Character is Dead It will be invisible to all other players
    /// </summary>
    [ClientRpc]
    public void RPCSetPlayerNameAndCharacterToGhosts()
    {
        myPlayerNameHandler.SetLayerToGhosts();
        myCharacterHandler.SetCharacterLayerToGhosts();
    }

    public virtual void SpawnDeadPrefabAndDie()
    {
        
        GameObject corpse = myCharacterHandler.GetCorpseByIndex(myCharacterHandler.CharacterCode);
        GameObject instantiatedCorpse = Instantiate(corpse, transform.position, Quaternion.identity);
        NetworkServer.Spawn(instantiatedCorpse);

        RPCSetPlayerNameAndCharacterToGhosts();
    }
    public virtual void DieByMurderer(int murdererCharacterCode)
    {

    }
}
