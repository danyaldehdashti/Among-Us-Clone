using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class MiniMapHandler : MonoBehaviour
{

    private GameObject miniMapInWorldObject;
    private GameObject miniMapInWorldObjectSecond;

    private float xMultiplier;
    private float yMultiplier;

    private GameObject miniMapInCanvasObject1;
    private GameObject miniMapInCanvasObject2;

    private MiniMapUiHandler myMiniMapUiHandler;

    void Start()
    {
        SceneManager.sceneLoaded += OnLoadNewScene;

    }
    private void OnLoadNewScene(Scene arg0, LoadSceneMode arg1)
    {
        SceneEnum sceneEnum = SceneChecker.CheckSceneType(arg0.name);
        if (sceneEnum == SceneEnum.fivePlayerClassic || sceneEnum == SceneEnum.tenPlayerClassic)
        {
            miniMapInWorldObject = MiniMapObjects.instance.miniMapCalculatorObject1;
            miniMapInWorldObjectSecond = MiniMapObjects.instance.miniMapCalculatorObject2;
        }

    }
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnLoadNewScene;
    }

    public void UpdatePositionInMiniMap()
    {
        Vector2 myPos = transform.position;
        Vector2 positionCalculator = miniMapInWorldObject.transform.position;

        float xPosOfRect, yPosOfRect;

        GetPositionOfRect(myPos, positionCalculator, out xPosOfRect, out yPosOfRect);
        myMiniMapUiHandler.SetPlayerPosition( new Vector2(xPosOfRect, yPosOfRect));
                                                            
    }
    public void UpdatePositionOfVoteButton()
    {
        Vector2 position = VoteButton.voteButton.transform.position;
        Vector2 positionCalculator = miniMapInWorldObject.transform.position;

        float xPosOfRect, yPosOfRect;

        GetPositionOfRect(position, positionCalculator, out xPosOfRect, out yPosOfRect);
        myMiniMapUiHandler.SetVoteButtonPosition(new Vector2(xPosOfRect, yPosOfRect));
    }
    public void UpdateMiniMap()
    {
        myMiniMapUiHandler.ClearAllIndicators();
        int myInGameID = GetComponent<PlayerBehaviour>().InGameID;

        var tasks = TaskObject.allTaskObjects;

        for(int i=0;i<tasks.Count;i++)
        {
            if (tasks[i].Task == null)
                continue;
            if (tasks[i].Task.detectiveID != myInGameID)
                continue;
            if (tasks[i].IsCompleted == true)
                continue;
            Vector2 miniGamePos = tasks[i].gameObject.transform.position;
            Vector2 positionCalculator = miniMapInWorldObject.transform.position;
            float xPosOfRect, yPosOfRect;
            GetPositionOfRect(miniGamePos, positionCalculator, out xPosOfRect, out yPosOfRect);

            myMiniMapUiHandler.SetANewTaskIndicator(new Vector2(xPosOfRect, yPosOfRect));
        }
        var fixLights = LightFix.allLightFixes;
        for (int i = 0; i < fixLights.Count; i++)
        {
            if (!fixLights[i].IsActive || fixLights[i].IsCompleted) continue;
            Vector2 fixLightPosition = fixLights[i].gameObject.transform.position;
            Vector2 positionCalculator = miniMapInWorldObject.transform.position;

            float xPosOfRect, yPosOfRect;
            GetPositionOfRect(fixLightPosition, positionCalculator, out xPosOfRect, out yPosOfRect);

            myMiniMapUiHandler.SetANewFixLightIndicator(new Vector2(xPosOfRect, yPosOfRect));

        }
        foreach (var bomb in Bomb.allBombs)
        {
            if (bomb.IsDormant) continue;
            if (!bomb.IsActive || bomb.IsDefused) continue;
            Vector2 bombPosition = bomb.transform.position;
            Vector2 positionCalculator = miniMapInWorldObject.transform.position;
            float xPosOfRect, yPosOfRect;
            GetPositionOfRect(bombPosition, positionCalculator, out xPosOfRect, out yPosOfRect);

            myMiniMapUiHandler.SetANewBombDefuseIndicator(new Vector2(xPosOfRect, yPosOfRect));
        }
    }

    private void GetPositionOfRect(Vector2 objectPositionInWorld, Vector2 positionCalculator, out float xPosOfRect, out float yPosOfRect)
    {
        float xDiff = objectPositionInWorld.x - positionCalculator.x;
        float yDiff = objectPositionInWorld.y - positionCalculator.y;

        xPosOfRect = miniMapInCanvasObject1.GetComponent<RectTransform>().position.x + xDiff * xMultiplier;
        yPosOfRect = miniMapInCanvasObject1.GetComponent<RectTransform>().position.y + yDiff * yMultiplier;
    }

    public void SetupMiniMapHandler(MiniMapUiHandler miniMapUiHandler)
    {
        myMiniMapUiHandler = miniMapUiHandler;
        miniMapInCanvasObject1 = myMiniMapUiHandler.miniMapObjectCalculateObject1;
        miniMapInCanvasObject2 = myMiniMapUiHandler.miniMapObjectCalculateObject2;
        myMiniMapUiHandler.SetMapSprite(MiniMapObjects.instance.spriteForMiniMap);
        CalculateMultipliers();
    }

    private void CalculateMultipliers()
    {
        Vector2 positionCalculator1 = miniMapInWorldObjectSecond.transform.position;
        Vector2 positionCalculator2 = miniMapInWorldObject.transform.position;
        float xDiff = positionCalculator1.x - positionCalculator2.x;
        float yDiff = positionCalculator1.y - positionCalculator2.y;

        Vector2 objectIndicatorInCanvas1 = miniMapInCanvasObject2.GetComponent<RectTransform>().position;
        Vector2 objectIndicatorInCanvas2 = miniMapInCanvasObject1.GetComponent<RectTransform>().position;

        xMultiplier = (objectIndicatorInCanvas1.x - objectIndicatorInCanvas2.x) / xDiff;
        yMultiplier = (objectIndicatorInCanvas1.y - objectIndicatorInCanvas2.y) / yDiff;
    }


}
