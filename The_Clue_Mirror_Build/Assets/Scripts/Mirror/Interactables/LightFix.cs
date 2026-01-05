using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightFix : NetworkBehaviour , IInteractable , IAIFinishTask , IAIFinishable
{
    public static List<LightFix> allLightFixes = new List<LightFix>();
    [SyncVar(hook = nameof(IsActiveHook))]
    private bool isActive = false;
    public bool IsActive
    {
        get => isActive;
        [Server]
        set => isActive = value;
    }
    [SyncVar(hook = nameof(IsCompletedHook))]
    private bool isCompleted = false;
    public bool IsCompleted
    {
        get => isCompleted;
        [Server]
        set => isCompleted = value;
    }
    [SerializeField] private GameObject lightFixInMapPrefab;
    private MiniIconInMap myLightFixObject = null;

    public void ActivateCorrespondingUIButton(CharacterUIHandler characterUIHandler, PlayerBehaviour playerHandler)
    {
        if (!IsActive) return;
        if (IsCompleted) return;
        characterUIHandler.ActivateFixLightButton();
        playerHandler.gameObject.GetComponent<TaskHandlerBehaviour>().CurrentFixLight = gameObject;
        if (!playerHandler.isLocalPlayer) return;
        if (myLightFixObject == null) return;
        myLightFixObject.ActivateHighlight();
    }
    public void DeactivateCorrespondingUIButton(CharacterUIHandler characterUIHandler, PlayerBehaviour playerHandler)
    {
        characterUIHandler.DeactivateFixLightButton();
        if (!playerHandler.isLocalPlayer) return;
        if (myLightFixObject == null) return;
        myLightFixObject.DeactivateHighlight();
    }
    [Server]
    public void CompleteFixTheLight()
    {
        if (isCompleted) return;
        IsCompleted = true;
        var allDone = true;
        for (int i = 0; i < allLightFixes.Count; i++)
        {
            if(!allLightFixes[i].IsCompleted)
            {
                allDone = false;
                break;
            }
        }
        if (!allDone) return;
        FindObjectOfType<LightSabotageManager>().FixLights();
    }
    public void IsActiveHook(bool oldValue, bool newValue)
    {
        if(newValue == true)
        {
            if(myLightFixObject== null) myLightFixObject = Instantiate(lightFixInMapPrefab).GetComponent<MiniIconInMap>();
            myLightFixObject.transform.position = transform.position;
            myLightFixObject.ActivateMiniGame();
        }
    }
    public void IsCompletedHook(bool oldValue, bool newValue)
    {
        if(newValue == true)
        {
            if (myLightFixObject == null) myLightFixObject = Instantiate(lightFixInMapPrefab).GetComponent<MiniIconInMap>();
            myLightFixObject.transform.position = transform.position;
            myLightFixObject.DeactivateMiniGame();
        }

    }
    private void Awake()
    {
        allLightFixes.Add(this);
    }
    private void OnDestroy()
    {
        allLightFixes.Remove(this);
    }

    public void ActOnTask() => CompleteFixTheLight();

    public bool IsFinished() => isCompleted;
}
