using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniMapObjects : MonoBehaviour
{
    [HideInInspector] public static MiniMapObjects instance;

    [Header("Fill These With GameObjects")]
    [SerializeField] public GameObject miniMapCalculatorObject1;
    [SerializeField] public GameObject miniMapCalculatorObject2;
    [Header("Fill These With Sprite Of Minimap")]
    [SerializeField] public Sprite spriteForMiniMap;

    private void Awake()
    {
        instance = this;
    }
}
