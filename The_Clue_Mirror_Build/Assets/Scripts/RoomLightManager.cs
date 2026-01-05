using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;

public class RoomLightManager : MonoBehaviour
{
    [SerializeField] private Light2D light2d;
    [SerializeField] private float timeToSwitchOnAndOff =1f;
    private float onIntensity = 1;
    private float offIntensity = 0;
    public bool IsLightOn { get; set; }
    public float StartTime { get; set; }
    private float startingIntensity;
    private void Start()
    {
        onIntensity = light2d.intensity;
        IsLightOn = light2d.enabled ? true : false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (!collision.gameObject.GetComponentInParent<PlayerBehaviour>().isLocalPlayer) return;
        IsLightOn = true;
        StartTime = Time.time;
        startingIntensity = light2d.intensity;
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (!collision.gameObject.GetComponentInParent<PlayerBehaviour>().isLocalPlayer) return;
        IsLightOn = false;
        StartTime = Time.time;
        startingIntensity = light2d.intensity;

    }
    private void Update()
    {
        if(IsLightOn)
        {
            if(Time.time - StartTime <timeToSwitchOnAndOff)
            {
                light2d.intensity = Mathf.Lerp(startingIntensity, onIntensity, Time.time - StartTime);
            }
        }
        else
        {
            if (Time.time - StartTime < timeToSwitchOnAndOff)
            {
                light2d.intensity = Mathf.Lerp(startingIntensity, offIntensity, Time.time - StartTime);
            }
        }
    }
}
