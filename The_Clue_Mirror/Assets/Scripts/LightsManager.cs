using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightsManager : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] GameObject globalLight;
    [SerializeField] List<RoomLightManager> allLights;
    [SerializeField] RoomLightManager initialLight;

    private bool isDead = false;

    public void SetGlobalLightOn()
    {
        isDead = true;
        for (int i = 0; i < allLights.Count; i++)
        {
            allLights[i].gameObject.SetActive(false);
        }
        globalLight.SetActive(true);
    }
    public void SetInitialState()
    {
        if (isDead)
        {
            for (int i = 0; i < allLights.Count; i++)
            {
                allLights[i].gameObject.SetActive(false);
            }
            globalLight.SetActive(true);
            return;
        }
        for (int i = 0; i < allLights.Count; i++)
        {
            allLights[i].IsLightOn = false;
            allLights[i].StartTime = Time.time;
        }
        initialLight.IsLightOn = true;
        initialLight.StartTime = Time.time;
    }
}
