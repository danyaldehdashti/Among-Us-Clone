using Mirror;
using UnityEngine;

public class PlayerDeath : DeathBehaviour
{
   

    [Header("Dependencies")]
    [SerializeField] private LightAndCamera myLightAndCamera;
    [SerializeField] private CharacterUIHandler myCharacterUIHandler;

    public override void DieHook(bool oldValue, bool newValue)
    {
        if (!isLocalPlayer) return;
        if (KickedByVote) return;
        if (newValue)
        {
            //moved logic to RPC

        }
        else
        {
            //Character Must Return To Life
            gameObject.layer = 7;
            myCharacterHandler.SpawnAliveCharacterAndDestroyGhost(myCharacterHandler.CharacterCode);
            myCharacterHandler.SetCharacterLayerToAlive();

        }

    }
    [TargetRpc]
    public void TargetDieByMurderer(int murdererCharacterCode)
    {
        myLightAndCamera.SetCameraSettingsToDead();
        gameObject.layer = 3;
        
        myCharacterUIHandler.ShowDeathNotice(murdererCharacterCode);
        myCharacterHandler.SpawnGhostAndDestroyLastCharacter(myCharacterHandler.CharacterCode);
    }
    public override void KickedByVoteHook(bool oldValue, bool newValue)
    {
        if (!isLocalPlayer) return;
        if (newValue)
        {

            gameObject.layer = 3;
            myLightAndCamera.SetCameraSettingsToDead();
            CMDSetCharacterToGhost();
            myCharacterHandler.SpawnGhostAndDestroyLastCharacter(myCharacterHandler.CharacterCode);
        }
        else
        {
            gameObject.layer = 7;
            myCharacterHandler.SetCharacterLayerToAlive();
            myCharacterHandler.SpawnAliveCharacterAndDestroyGhost(myCharacterHandler.CharacterCode);

        }
    }
    public override void DieByMurderer(int murdererCharacterCode)
    {
        TargetDieByMurderer(murdererCharacterCode);
    }
    [Command]
    void CMDSetCharacterToGhost()
    {
        IsDead = true;

        RPCSetPlayerNameAndCharacterToGhosts();
    }
}
