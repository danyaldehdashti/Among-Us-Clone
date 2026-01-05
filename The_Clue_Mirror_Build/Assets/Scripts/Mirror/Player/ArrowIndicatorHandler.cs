using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
public class ArrowIndicatorHandler : NetworkBehaviour
{
    [Header("Dependency")]
    [SerializeField] private CharacterUIHandler myCharacterUIHandler;
    [HideInInspector] private GameObject myCanvas = null;
    [Header("Prefab Dependency")]
    [SerializeField] private GameObject lightFixIndicatorPrefab;
    [SerializeField] private GameObject bombDefuseIndicatorPrefab;
    [Header("Depndency Settings")]
    [SerializeField] private float limitOfDistanceThatArrowShouldBeUsed = 20f;
    [SerializeField] private float radiusPositionOfArrows = 100f;
    [Header("Pool Count Light Fix Indicator")]
    [SerializeField] private int lightFixIndicatorPoolCount = 5;
    [SerializeField] private int bombDefuseIndicatorPoolCount = 3;

    private List<GameObject> bombDefuseIndicatorPool = new List<GameObject>();
    private List<GameObject> bombDefuseIndicators = new List<GameObject>();

    private List<GameObject> lightFixIndicatorPool = new List<GameObject>();
    private List<GameObject> lightFixIndicators = new List<GameObject>();
    private void Start()
    {
        if (!isLocalPlayer) return;
        FillPool(lightFixIndicatorPool, lightFixIndicatorPrefab, lightFixIndicatorPoolCount);

        FillPool(bombDefuseIndicatorPool, bombDefuseIndicatorPrefab, bombDefuseIndicatorPoolCount);

    }
    public void FillPool(List<GameObject> pool,GameObject prefab,int count)
    {
        for (int i = 0; i < count; i++)
        {
            var newArrow = Instantiate(prefab);
            newArrow.SetActive(false);
            pool.Add(newArrow);
        }
    }
    public void Update()
    {
        if (!isLocalPlayer) return;
        if (myCanvas == null)
        {
            if (myCharacterUIHandler.myCanvas == null) return;
            myCanvas = myCharacterUIHandler.myCanvas;
            for (int i = 0; i < lightFixIndicatorPool.Count; i++)
            {
                lightFixIndicatorPool[i].transform.SetParent(myCanvas.transform);
            }
            for(int i=0;i<bombDefuseIndicatorPool.Count;i++)
            {
                bombDefuseIndicatorPool[i].transform.SetParent(myCanvas.transform);
            }
        }
        HandleLightFixIndicators();
        HandleBombDefuseIndicators();
    }
    private void HandleBombDefuseIndicators()
    {
        var activeBombs = 0;
        foreach (var bomb in Bomb.allBombs)
        {
            if (bomb.IsDormant) continue;
            if (bomb.IsActive && !bomb.IsDefused) activeBombs++;
        }
        MatchCountOfObjectsNeeded(activeBombs, bombDefuseIndicators, bombDefuseIndicatorPool);
        if(activeBombs>= 1)
        {
            for (int i = 0; i < Bomb.allBombs.Count; i++)
            {
                var bomb = Bomb.allBombs[i];
                Vector3 directionalVector = bomb.transform.position - transform.position;
                Vector3 normalizedDirectionalVector = Vector3.Normalize(directionalVector);
                var arrow = bombDefuseIndicators[i];
                arrow.GetComponent<RectTransform>().anchoredPosition = new Vector2(
               normalizedDirectionalVector.x * radiusPositionOfArrows,
               normalizedDirectionalVector.y * radiusPositionOfArrows);

                SetDirectionOfArrow(normalizedDirectionalVector, arrow);
                float distance = Vector3.Distance(bomb.transform.position, transform.position);
                if (distance <= limitOfDistanceThatArrowShouldBeUsed) arrow.SetActive(false);
                else arrow.SetActive(true);
            }
        }
    }
    private void HandleLightFixIndicators()
    {
        var activeLightFixes = 0;
        foreach (var lightFix in LightFix.allLightFixes)
        {
            if (lightFix.IsActive && !lightFix.IsCompleted) activeLightFixes++;
        }

        MatchCountOfObjectsNeeded(activeLightFixes,lightFixIndicators,lightFixIndicatorPool);
        if (activeLightFixes >= 1)
        {
            for (int i = 0; i < LightFix.allLightFixes.Count; i++)
            {
                var lightFixObject = LightFix.allLightFixes[i];

                Vector3 directionalVector = lightFixObject.transform.position - transform.position;

                Vector3 normalizedDirectionalVector = Vector3.Normalize(directionalVector);
                var arrow = lightFixIndicators[i];
                arrow.GetComponent<RectTransform>().anchoredPosition = new Vector2(
               normalizedDirectionalVector.x * radiusPositionOfArrows,
               normalizedDirectionalVector.y * radiusPositionOfArrows);

                SetDirectionOfArrow(normalizedDirectionalVector, arrow);
                float distance = Vector3.Distance(lightFixObject.transform.position, transform.position);
                if (distance <= limitOfDistanceThatArrowShouldBeUsed) arrow.SetActive(false);
                else arrow.SetActive(true);
            }
        }
    }

    public void MatchCountOfObjectsNeeded(int objectsNeeded,List<GameObject> activeObjects, List<GameObject> pool)
    {
        if (objectsNeeded == activeObjects.Count) return;
        //More Objects Should Be added To List
        if(objectsNeeded > activeObjects.Count)
        {
            if(pool.Count >= objectsNeeded - activeObjects.Count)
            {
                for (int i = 0; i < objectsNeeded - activeObjects.Count; i++)
                {
                    activeObjects.Add(pool[pool.Count - 1]);
                    pool.RemoveAt(pool.Count - 1);
                    activeObjects[activeObjects.Count - 1].SetActive(true);
                }
            }
            return;
        }
        //Some Objects Must Be removed
        if (objectsNeeded < activeObjects.Count)
        {
            for (int i = 0; i < activeObjects.Count - objectsNeeded; i++)
            {
                pool.Add(activeObjects[activeObjects.Count - 1]);
                activeObjects.RemoveAt(activeObjects.Count - 1);
                pool[pool.Count - 1].SetActive(false);
            }
            return;
        }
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
}
