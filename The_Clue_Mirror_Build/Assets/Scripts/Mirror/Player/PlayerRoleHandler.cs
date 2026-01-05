using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRoleHandler : RoleHandlerBehaviour
{
   
    [Header("Prefabs")]
    [SerializeField] private GameObject murdererStartingAnimation;
    [SerializeField] private GameObject venterStartingAnimation;
    [SerializeField] private GameObject detectiveStartingAnimation;
    [Header("Dependency")]
    [SerializeField] private LightAndCamera myLightAndCamera;
    [SerializeField] private CharacterHandlerBehaviour myCharacterHandler;
    [SerializeField] private CharacterUIHandler myCharacterUIHandler;

    private GameObject startingAnimation;

    public override void MurdererHook(bool oldValue, bool newValue)
    {
        gameObject.layer = 7;
        if (!isLocalPlayer) return;
        if (newValue)
        {
            myLightAndCamera.SpawnCameraAndLights();
            myCharacterUIHandler.SpawnUIElementsForMurderer();

            startingAnimation = Instantiate(murdererStartingAnimation, transform);
            startingAnimation.GetComponent<StartingAnimation>().SetCharacterPortrait(myCharacterHandler.CharacterCode);
            StartCoroutine(CheckAnimationIsDone());

            myCharacterHandler.SetCharacterLayerToAlive();
            myCharacterHandler.SetMyCharacterLayerAndCharacter();
        }
        else
        {
            myLightAndCamera.DespawnCameraAndLights();
            myCharacterUIHandler.DespawnUIElementsForMurderer();
        }


    }
    public override void DetectiveHook(bool oldValue, bool newValue)
    {
        gameObject.layer = 7;
        if (!isLocalPlayer) return;
        if (newValue)
        {
            myLightAndCamera.SpawnCameraAndLights();
            myCharacterUIHandler.SpawnUIElementForDetective();

            startingAnimation = Instantiate(detectiveStartingAnimation, transform);
            startingAnimation.GetComponent<StartingAnimation>().SetCharacterPortrait(myCharacterHandler.CharacterCode);
            StartCoroutine(CheckAnimationIsDone());

            myCharacterHandler.SetCharacterLayerToAlive();
            myCharacterHandler.SetMyCharacterLayerAndCharacter();
        }
        else
        {
            myLightAndCamera.DespawnCameraAndLights();
            myCharacterUIHandler.DespawnUIElementsForDetective();
        }

    }
    public override void VenterHook(bool oldValue, bool newValue)
    {
        gameObject.layer = 7;
        if (!isLocalPlayer) return;
        if (newValue)
        {
            myLightAndCamera.SpawnCameraAndLights();
            myCharacterUIHandler.SpawnUIElementForDetective();
            startingAnimation = Instantiate(venterStartingAnimation, transform);
            startingAnimation.GetComponent<StartingAnimation>().SetCharacterPortrait(myCharacterHandler.CharacterCode);
            StartCoroutine(CheckAnimationIsDone());

            myCharacterHandler.SetCharacterLayerToAlive();
            myCharacterHandler.SetMyCharacterLayerAndCharacter();
        }
        else
        {
            myLightAndCamera.DespawnCameraAndLights();
            myCharacterUIHandler.DespawnUIElementsForVenter();
        }

    }
    IEnumerator CheckAnimationIsDone()
    {
        float timePassed = 0;
        //Magic Number Warning
        while (timePassed <= 6.5f)
        {
            timePassed += Time.deltaTime;
            yield return null;
        }
        Destroy(startingAnimation);
        GetComponentInChildren<MoveMentController>().ableToMove = true;
    }
}

