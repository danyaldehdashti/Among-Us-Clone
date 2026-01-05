using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FireSlider : MonoBehaviour
{
    [Header("Dependency")]
    
    [SerializeField] private float emptyingSpeed;

    [SerializeField] private float inputSpeed;
    
    
    private Slider _slider;

    private bool isFillWell = false;

    private void Awake()
    {
        _slider = GetComponent<Slider>();
    }

    private void Update()
    {
        if (!isFillWell)
        {
            _slider.value -= Time.deltaTime * emptyingSpeed;
            CheckWaterAmount();
        }
    }

    private void CheckWaterAmount()
    {
        if (_slider.value > 0.85f)
        {
            isFillWell = true;

            FireManager wellManager = FindObjectOfType<FireManager>();
            
            wellManager.GamaIsDone();
        }
    } 

    public void InputWater()
    {
        if (isFillWell)
        {
            return;
        }
        _slider.value += inputSpeed;
    }
}
