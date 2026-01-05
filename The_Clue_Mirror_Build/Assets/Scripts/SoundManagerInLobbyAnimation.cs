using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundManagerInLobbyAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator = null;

    [SerializeField] private Image mic;
    [SerializeField] private Image sound;

    [SerializeField] private Sprite micOn;
    [SerializeField] private Sprite micOff;
    
    [SerializeField] private Sprite soundOn;
    [SerializeField] private Sprite soundOff;

    
    private int _mode = 1;
    private int _micMode = 1;
    private int _soundMode = 1;

    private void OpenMenu()
    {
        animator.SetBool("Open",true);
        animator.SetBool("Close",false);
    }

    private void CloseMenu()
    {
        animator.SetBool("Close",true);
        animator.SetBool("Open",false);
    }

    public void OnButtonAnimationHandler()
    {
        if (_mode == 1)
        {
            OpenMenu();
            _mode = 2;
        }
        else if (_mode == 2)
        {
            CloseMenu();
            _mode = 1;
        }
    }
    
    public void OnButtonMicHandler()
    {
        if (_micMode == 1)
        {
            mic.sprite = micOff;
            _micMode = 2;
        }
        else if (_micMode == 2)
        {
            mic.sprite = micOn;
            _micMode = 1;
        }
    }
    
    public void OnButtonSoundHandler()
    {
        if (_soundMode == 1)
        {
            sound.sprite = soundOff;
            _soundMode = 2;
        }
        else if (_soundMode == 2)
        {
            sound.sprite = soundOn;
            _soundMode = 1;
        }
    }
}
