using System.Collections.Generic;
using UnityEngine;

public class Slide : MonoBehaviour
{
    [SerializeField] private List<GameObject> _slides = new List<GameObject>();
    private int _activeSlideIndex = 0;
    private void OnEnable()
    {
        _slides[_activeSlideIndex].SetActive(false);
        _activeSlideIndex = 0;
        _slides[_activeSlideIndex].SetActive(true);
    }
    public void ActivateSlide(int index)
    {
        if (index == _activeSlideIndex) return;
        _slides[_activeSlideIndex].SetActive(false);
        _activeSlideIndex = index;
        _slides[_activeSlideIndex].SetActive(true);
        
    }
}
