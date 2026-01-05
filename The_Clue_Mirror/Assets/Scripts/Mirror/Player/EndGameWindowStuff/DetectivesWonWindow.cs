using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DetectivesWonWindow : MonoBehaviour, IEndGameWindow
{
    [Header("Dependency")]
    [Header("Double Murderer")]
    [SerializeField] private Image firstMurdererImage;
    [SerializeField] private Image secondMurdererImage;
    [Header("Solo Murderer")]
    [SerializeField] private Image soloMurderer;
    [Header("Murderer Sprites")]
    [SerializeField] private List<Sprite> murdererSprites = new List<Sprite>();

    private static readonly int detectivesWinAnimation = Animator.StringToHash("DetectivesWin");
    public void SetMurdererCharacterCodes(int firstMurderer, int secondMurderer)
    {
        if (secondMurderer == -1)
        {
            soloMurderer.gameObject.SetActive(true);
            soloMurderer.sprite = murdererSprites[firstMurderer];
            GetComponent<Animator>().Play(detectivesWinAnimation);
            return;
        }
        firstMurdererImage.gameObject.SetActive(true);
        secondMurdererImage.gameObject.SetActive(true);
        firstMurdererImage.sprite = murdererSprites[firstMurderer];
        secondMurdererImage.sprite = murdererSprites[secondMurderer];
        GetComponent<Animator>().Play(detectivesWinAnimation);
    }
}