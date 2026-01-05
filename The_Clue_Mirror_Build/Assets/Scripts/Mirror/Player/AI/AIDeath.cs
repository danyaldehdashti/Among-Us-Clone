
using Mirror;
using System;
using UnityEngine;

public class AIDeath : DeathBehaviour
{
    /// <summary>
    /// These Overrids changed Because they depend On Each Other
    /// </summary>
    public override bool IsDead 
    { 
        get => base.IsDead;
        [Server]
        set
        {
            
            base.IsDead = value;
            DieHook(IsDead, value);
        }
    }

    public override bool KickedByVote 
    { 
        get => base.KickedByVote;
        [Server]
        set
        {
            
            base.KickedByVote = value;
            KickedByVoteHook(KickedByVote, value);
        }
    }

    public override void DieHook(bool oldValue, bool newValue)
    {
        if (KickedByVote) return;
        if (newValue)
        {
            //Moved To DieByMurderer

        }
        else
        {
            //Character Must Return To Life
            gameObject.layer = 7;
            myCharacterHandler.SpawnAliveCharacterAndDestroyGhost(myCharacterHandler.CharacterCode);
            myCharacterHandler.SetCharacterLayerToAlive();

        }
    }

    public override void DieByMurderer(int murdererCharacterCode)
    {
        gameObject.layer = 3;
        myCharacterHandler.SpawnGhostAndDestroyLastCharacter(myCharacterHandler.CharacterCode);
    }
    public override void KickedByVoteHook(bool oldValue, bool newValue)
    {
        if (newValue)
        {
            
            gameObject.layer = 3;
            SetCharacterToGhost();
            myCharacterHandler.SpawnGhostAndDestroyLastCharacter(myCharacterHandler.CharacterCode);
        }
        else
        {
            gameObject.layer = 7;
            myCharacterHandler.SetCharacterLayerToAlive();
            myCharacterHandler.SpawnAliveCharacterAndDestroyGhost(myCharacterHandler.CharacterCode);

        }
    }
    public override void SpawnDeadPrefabAndDie()
    {
        base.SpawnDeadPrefabAndDie();
    }

    void SetCharacterToGhost()
    {
        

        RPCSetPlayerNameAndCharacterToGhosts();
    }
}

