using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayListAnimationManager : MonoBehaviour
{
    [SerializeField] private Animator playListAnimator = null;

    private int mode = 1;

    public void OpenMenu()
    {
        playListAnimator.SetBool("Open",true);
        playListAnimator.SetBool("Close",false);
    }

    public void CloseMenu()
    {
        playListAnimator.SetBool("Close",true);
        playListAnimator.SetBool("Open",false);
    }

    public void OnButtonOpenCloseMenu()
    {
        if (mode == 1)
        {
            OpenMenu();
            mode = 2;
        }
        else if (mode == 2)
        {
            CloseMenu();
            mode = 1;
        }
    }
}

