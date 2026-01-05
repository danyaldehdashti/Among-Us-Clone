using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MiniMapUiHandler : MonoBehaviour
{
    [Header("Prefab Dependency")]
    [SerializeField] GameObject taskIndicatorPrefab;
    [SerializeField] GameObject fixLightIndicatorPrefab;
    [SerializeField] GameObject bombDefuseIndicatorPrefab;
    [Header("Object References Dependencies")]
    [SerializeField] private GameObject voteButton;
    [SerializeField] private GameObject miniMapSpriteObject;
    [SerializeField] GameObject taskIndicatorParent;
    [SerializeField]  GameObject miniMapIndicator;
    [SerializeField] public GameObject miniMapObjectCalculateObject1;
    [SerializeField] public GameObject miniMapObjectCalculateObject2;
    private List<GameObject> miniMapTaskIndicators = new List<GameObject>();
    private List<GameObject> miniMapFixLightIndicators = new List<GameObject>();
    private List<GameObject> miniMapBombDefuseIndicators = new List<GameObject>();

    public void ClearAllIndicators()
    {
        for (int i = 0; i < miniMapTaskIndicators.Count; i++)
        {
            Destroy(miniMapTaskIndicators[i]);
        }
        miniMapTaskIndicators.Clear();
        for (int i = 0; i < miniMapFixLightIndicators.Count; i++)
        {
            Destroy(miniMapFixLightIndicators[i]);
        }
        miniMapFixLightIndicators.Clear();
        for (int i = 0; i < miniMapBombDefuseIndicators.Count; i++)
        {
            Destroy(miniMapBombDefuseIndicators[i]);
        }
        miniMapBombDefuseIndicators.Clear();
    }

    public void SetPlayerPosition(Vector2 positionOfIndicator)
    {
        miniMapIndicator.GetComponent<RectTransform>().position = positionOfIndicator;
    }
    public void SetVoteButtonPosition(Vector2 positionOfIndicator)
    {
        voteButton.GetComponent<RectTransform>().position = positionOfIndicator;
    }
    public void SetANewTaskIndicator(Vector2 positionOfTaskIndicator)
    {
        GameObject newTaskIndicator = Instantiate(taskIndicatorPrefab, taskIndicatorParent.transform);
        newTaskIndicator.GetComponent<RectTransform>().position = positionOfTaskIndicator;
        miniMapTaskIndicators.Add(newTaskIndicator);
    }
    public void SetANewFixLightIndicator(Vector2 positionOfFixLightIndicator)
    {
        GameObject newFixLightIndicator = Instantiate(fixLightIndicatorPrefab, taskIndicatorParent.transform);
        newFixLightIndicator.GetComponent<RectTransform>().position = positionOfFixLightIndicator;
        miniMapFixLightIndicators.Add(newFixLightIndicator);
    }

    public void SetANewBombDefuseIndicator(Vector2 positionOfBombDefuseIndicator)
    {
        GameObject newBombDefuseIndicator = Instantiate(bombDefuseIndicatorPrefab, taskIndicatorParent.transform);
        newBombDefuseIndicator.GetComponent<RectTransform>().position = positionOfBombDefuseIndicator;
        miniMapBombDefuseIndicators.Add(newBombDefuseIndicator);
    }
    public void SetMapSprite(Sprite miniMapSprite)
    {
        miniMapSpriteObject.GetComponent<Image>().sprite = miniMapSprite;
    }
}
