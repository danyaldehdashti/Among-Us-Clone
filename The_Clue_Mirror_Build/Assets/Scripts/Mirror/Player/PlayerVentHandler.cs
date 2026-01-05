using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerVentHandler : VentHandlerBehaviour
{

    
    [Header("Dependency")]
    [SerializeField] private CharacterHandlerBehaviour myCharacterHandler;
    [SerializeField] private NameHandlerBehaviour myPlayerNameHandler;

    [Header("Dependency Fill With Arrows")]
    [SerializeField] private GameObject arrowPrefab;
    [Range(100f,400f)]
    [SerializeField] private float radiusPositionOfArrows = 100f;
    

    private GameObject myCanvas = null;
    private List<Button> arrowButtons = new List<Button>();



    public override void GetOutOfVent()
    {
        if (CurrentVent == null) return;
        myCharacterHandler.myCharacter.GetComponent<MoveMentController>().GetComponent<NetworkAnimator>().SetTrigger(VentOutTriggerCharacter);
        ClearButtonsList();
        CmdGetOutOfVent(CurrentVent);
    }
    [Command]
    private void CmdGetOutOfVent(GameObject currentVent)
    {
        GetComponent<NetworkTransform>().interpolatePosition = true;
        IsVenting = false;
        currentVent.GetComponent<Vent>().GetComponent<NetworkAnimator>().SetTrigger(ventTriggerForVent);
    }
    public override void GetOutOfVentForReset() => TargetGetOutOfVent();
    [TargetRpc]
    public void TargetGetOutOfVent() => GetOutOfVent();

    public override void GoInVent()
    {
        if (CurrentVent == null) return;

        myCharacterHandler.myCharacter.GetComponent<MoveMentController>().GetComponent<NetworkAnimator>().SetTrigger(VentInTriggerCharacter);
        transform.position = CurrentVent.transform.position;
        vent = CurrentVent.GetComponent<Vent>();


        //Setup Arrows
        SetUpArrows();

        CmdGoInVent(CurrentVent);
    }

    private void SetUpArrows()
    {
        for (int i = 0; i < vent.linkedVents.Count; i++)
        {
            //Calculate The Position Of The Directional Vector and Normalize
            Vector3 directionalVector = vent.linkedVents[i].transform.position - transform.position;
            Vector3 normalizedDirectionalVector = Vector3.Normalize(directionalVector);
            //Calculate The Distance THat The arrow is Gonna Be Placed
            var newArrow = Instantiate(arrowPrefab, myCanvas.transform);

            newArrow.GetComponent<RectTransform>().anchoredPosition = new Vector2(
                normalizedDirectionalVector.x * radiusPositionOfArrows,
                normalizedDirectionalVector.y * radiusPositionOfArrows);
            SetDirectionOfArrow(normalizedDirectionalVector, newArrow);

            arrowButtons.Add(newArrow.GetComponent<Button>());
            
            var index = i;
            arrowButtons[i].onClick.AddListener(delegate { GoToOtherVent(index); });
        }
    }

    public override void GoToOtherVent(int indexOfVent)
    {
        base.GoToOtherVent(indexOfVent);

        ClearButtonsList();
        SetUpArrows();
    }

    private void ClearButtonsList()
    {
        for (int i = 0; i < arrowButtons.Count; i++)
        {
            Destroy(arrowButtons[i].gameObject);
        }
        arrowButtons.Clear();
    }

    private static void SetDirectionOfArrow(Vector3 normalizedDirectionalVector, GameObject newArrow)
    {
        float angle = 0;
        var offsetBasedOnX = 0;
        float x = normalizedDirectionalVector.x;
        float y = normalizedDirectionalVector.y;
        if (x < 0) offsetBasedOnX += 180;
        if (x == 0)
        {
            if (y == 0) angle = 0;
            if (y > 0) angle = 90;
            if (y < 0) angle = 270;
        }
        else
        {
            float rad = Mathf.Atan(y / x);
            float deg = rad * Mathf.Rad2Deg;
            angle = deg + offsetBasedOnX;
        }
        Quaternion rotation = Quaternion.identity;
        //This variable is for sprite offset angle
        var spriteOffset = -90f;
        rotation.eulerAngles = new Vector3(0, 0, angle + spriteOffset);
        newArrow.GetComponent<RectTransform>().rotation = rotation;
    }

    public void SetCanvas(GameObject canvas)
    {
        if (myCanvas != null) return;
        myCanvas = canvas;
    }
    [Command]
    public void CmdGoInVent(GameObject currentVent)
    {
        if (IsVenting)
        {
            myCharacterHandler.myCharacter.GetComponent<MoveMentController>().GetComponent<NetworkAnimator>().SetTrigger(VentOutTriggerCharacter);
            return;
        }
        GetComponent<NetworkTransform>().interpolatePosition = false;
        IsVenting = true;

        currentVent.GetComponent<Vent>().GetComponent<NetworkAnimator>().SetTrigger(ventTriggerForVent);

    }
    public override void HandleVenting(bool oldValue, bool newValue)
    {
        if (newValue == true)
        {
            GetComponent<NetworkTransform>().interpolatePosition = false;
            myPlayerNameHandler.SetCanvasToVent();
            if (!isLocalPlayer) return;

        }
        else
        {
            GetComponent<NetworkTransform>().interpolatePosition = true;
            myPlayerNameHandler.SetCanvasToDefault();
            if (!isLocalPlayer) return;

        }
    }
}
