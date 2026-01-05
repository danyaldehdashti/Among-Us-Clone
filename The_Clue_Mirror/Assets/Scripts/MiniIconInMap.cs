using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniIconInMap : MonoBehaviour
{
    [SerializeField] private GameObject highlightObject;

    public void ActivateHighlight()
    {
        highlightObject.SetActive(true);
    }
    public void DeactivateHighlight()
    {
        highlightObject.SetActive(false);
    }
    public void DeactivateMiniGame()
    {
        gameObject.SetActive(false);
    }
    public void ActivateMiniGame()
    {
        gameObject.SetActive(true);
    }

}
