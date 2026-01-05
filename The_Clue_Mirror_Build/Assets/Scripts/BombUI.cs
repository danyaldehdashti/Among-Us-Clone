using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BombUI : MonoBehaviour
{
    [Header("Dependency")]
    [SerializeField] private TMP_Text bombTimerText;
    

    public void SetBombTimer(int bombTimer)
    {
        bombTimerText.text = bombTimer.ToString();
    }

}
