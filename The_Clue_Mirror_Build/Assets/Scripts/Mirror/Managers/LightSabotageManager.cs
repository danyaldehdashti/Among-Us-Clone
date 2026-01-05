using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightSabotageManager : NetworkBehaviour
{
    [SyncVar(hook = nameof(LightSabotageCooldownHook))]
    private int lightSabotageCooldownRemaining = 30;
    public int LightSabotageCooldownRemaining { get => lightSabotageCooldownRemaining; [Server]set => lightSabotageCooldownRemaining = value; }

    [SyncVar(hook = nameof(LightSabotagedHook))]
    private bool isLightSabotaged = false;
    public bool IsLightSabotaged { get => isLightSabotaged; [Server]set => isLightSabotaged = value; }
    [Header("Dependency")]
    [SerializeField] private int startingLightSabotageCooldown = 30;

    
    
    private RoleHandlerBehaviour localRoleHandler = null;
    private CharacterUIHandler localCharacterUIHandler = null;
    [HideInInspector] public GameManager gameManager;



    public void LightSabotagedHook(bool oldValue,bool newValue)
    {

        if (localRoleHandler == null) return;
        if (!localRoleHandler.IsMurderer) return;
        //light Sabotaged
        if(newValue ==true)
        {
            localCharacterUIHandler.DeactivateLightSabotageButton();
        }
 
    }
    public void LightSabotageCooldownHook(int oldValue,int newValue)
    {
        if (localRoleHandler == null) return;
        if (!localRoleHandler.IsMurderer) return;
        if (newValue > 0) localCharacterUIHandler.DeactivateLightSabotageButton();
        if(newValue==0) localCharacterUIHandler.ActivateLightSabotageButton();

        localCharacterUIHandler.UpdateLightSabotageCooldown(newValue);
    }
    [Server]
    public void SabotageLights()
    {
        if (IsLightSabotaged == true) return;
        IsLightSabotaged = true;
        SabotageLightsForAliveDetectives();
        for (int i = 0; i < LightFix.allLightFixes.Count; i++)
        {
            LightFix.allLightFixes[i].IsCompleted = false;
            LightFix.allLightFixes[i].IsActive = true;
        }
    }
    [Server]
    public void FixLights()
    {
        if (IsLightSabotaged == false) return;
        IsLightSabotaged = false;
        FixLightsForAliveDetectives();
        for (int i = 0; i < LightFix.allLightFixes.Count; i++)
        {
            LightFix.allLightFixes[i].IsActive = false;
        }
        LightSabotageCooldownRemaining = startingLightSabotageCooldown;
    }
    [Server]
    private void FixLightsForAliveDetectives()
    {
        for (int i = 0; i < gameManager.detectiveInfos.Count; i++)
        {
            var detective = gameManager.detectiveInfos[i];
            if (!detective.alive) continue;
            var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[detective.detectiveID];
            var lightSabotageHandler = playerObject.GetComponent<LightSabotageHandlerBehaviour>();
            lightSabotageHandler.FixLights();
        }
    }
    [Server]
    private void SabotageLightsForAliveDetectives()
    {
        for (int i = 0; i < gameManager.detectiveInfos.Count; i++)
        {
            var detective = gameManager.detectiveInfos[i];
            if (!detective.alive) continue;
            var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[detective.detectiveID];
            var lightSabotageHandler = playerObject.GetComponent<LightSabotageHandlerBehaviour>();
            lightSabotageHandler.SabotageMyLights();
        }
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        localRoleHandler = NetworkClient.connection.identity.GetComponent<RoleHandlerBehaviour>();
        localCharacterUIHandler = localRoleHandler.GetComponent<CharacterUIHandler>();
    }
    public override void OnStartServer()
    {
        base.OnStartServer();
        StartCoroutine(LightSabotageCooldownManager());
    }
    IEnumerator LightSabotageCooldownManager()
    {
        while(true)
        {
            if(gameManager.gameIsRunning && !IsLightSabotaged && LightSabotageCooldownRemaining>=0)
            {
                yield return new WaitForSeconds(1f);
                LightSabotageCooldownRemaining -= 1;
            }
            yield return null;
        }
    }
}
