using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightAndCamera : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] public Camera myCameraPrefab;
    [SerializeField] public GameObject lightAndShadowCastersPrefab;
    [SerializeField] public GameObject myLightPrefab;
    [Header("Sabotage Light Settings")]
    [SerializeField] private float timeToSwitchOnAndOff = 1f;
    [SerializeField] private float fixedLightRadius = 7.8f;
    [SerializeField] private float sabotagedLightRadius = 4f;

    [HideInInspector] public bool isLightSabotaged = false;
    
    private float startTimeOfSabotageToggle = 0f;
    private float startingRadius = 0f;
    private Camera myCamera;
    private LightsManager lightManager;
    private GameObject myLight;
    private UnityEngine.Rendering.Universal.Light2D my2dLight;
    public void SpawnCameraAndLights()
    {
        //Magic Number Warning
        Vector3 newPos = new Vector3(transform.position.x, transform.position.y, -16.45f);
        Camera instantiatedCamera = Instantiate(myCameraPrefab, newPos, Quaternion.identity, transform);

        myCamera = instantiatedCamera;

        myCamera.cullingMask &= ~(1 << LayerMask.NameToLayer("Ghosts"));

        var instantiatedLightObject = Instantiate(lightAndShadowCastersPrefab, Vector3.zero, Quaternion.identity);

        lightManager = instantiatedLightObject.GetComponent<LightsManager>();

        var instantiatedMyLight = Instantiate(myLightPrefab, transform);
        instantiatedMyLight.transform.localPosition = Vector3.zero;
        myLight = instantiatedMyLight;
        my2dLight = myLight.GetComponent<UnityEngine.Rendering.Universal.Light2D>();
    }
    public void DespawnCameraAndLights()
    {
        Destroy(myCamera.gameObject);
        Destroy(lightManager.gameObject);
        Destroy(myLight);
    }
    public void SetCameraSettingsToDead()
    {
        Debug.Log("Camera Is Being set to Ghosts");
        myCamera.cullingMask |= 1 << LayerMask.NameToLayer("Ghosts");
        myLight.SetActive(false);
        lightManager.SetGlobalLightOn();
    }
    public void SetLightsToInitialState()
    {
        lightManager.SetInitialState();
    }
    public void LightSabotaged()
    {
        isLightSabotaged = true;
        startingRadius = my2dLight.pointLightOuterRadius;
        startTimeOfSabotageToggle = Time.time;
    }
    public void LightFixed()
    {
        isLightSabotaged = false;
        startingRadius = my2dLight.pointLightOuterRadius;
        startTimeOfSabotageToggle = Time.time;
    }
    public void Update()
    {
        if (myLight == null) return;
        if(isLightSabotaged)
        {
            if(Time.time - startTimeOfSabotageToggle <timeToSwitchOnAndOff)
            {
                my2dLight.pointLightOuterRadius = Mathf.Lerp(startingRadius, sabotagedLightRadius, Time.time - startTimeOfSabotageToggle);
            }
        }
        else
        {
            if (Time.time - startTimeOfSabotageToggle < timeToSwitchOnAndOff)
            {
                my2dLight.pointLightOuterRadius = Mathf.Lerp(startingRadius, fixedLightRadius, Time.time - startTimeOfSabotageToggle);
            }
        }
    }
}
