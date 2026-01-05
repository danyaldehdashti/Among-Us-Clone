using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
[Serializable]
public class MurderersWinSprites
{
    public List<Sprite> orderedSprites = new List<Sprite>();
}
public class MurderersWonWindow : MonoBehaviour, IEndGameWindow
{
    [Header("Dependency")]
    [Header("Double Murderer")]
    [SerializeField] private Image firstMurdererImage;
    [SerializeField] private Image secondMurdererImage;
    [Header("Solo Murderer")]
    [SerializeField] private Image soloMurdererImage;
    [Header("MurdererImages")]
    [SerializeField] private List<MurderersWinSprites> murderersWinSprites;


    private static readonly int murdererWinAnimation = Animator.StringToHash("MurderersWin");
    public void SetMurdererCharacterCodes(int firstMurderer, int secondMurderer)
    {
        if (secondMurderer == -1)
        {
            StartCoroutine(SoloMurdererCoRoutine(murderersWinSprites[firstMurderer]));
            return;
        }
        StartCoroutine(DoubleMurderersCoRoutine(murderersWinSprites[firstMurderer], murderersWinSprites[secondMurderer]));
    }
    private IEnumerator SoloMurdererCoRoutine(MurderersWinSprites soloMurdererSprites)
    {
        soloMurdererImage.gameObject.SetActive(true);
        int i = 0;
        while (i != soloMurdererSprites.orderedSprites.Count)
        {
            soloMurdererImage.gameObject.SetActive(true);
            soloMurdererImage.sprite = soloMurdererSprites.orderedSprites[i];
            i++;
            yield return new WaitForSeconds(0.5f);
        }
        GetComponent<Animator>().Play(murdererWinAnimation);
    }
    private IEnumerator DoubleMurderersCoRoutine(MurderersWinSprites firstMurderer, MurderersWinSprites secondMurderer)
    {
        firstMurdererImage.gameObject.SetActive(true);
        secondMurdererImage.gameObject.SetActive(true);
        int i = 0;
        while (i != firstMurderer.orderedSprites.Count)
        {
            firstMurdererImage.sprite = firstMurderer.orderedSprites[i];
            secondMurdererImage.sprite = secondMurderer.orderedSprites[i];
            i++;
            yield return new WaitForSeconds(0.5f);
        }
        GetComponent<Animator>().Play(murdererWinAnimation);
    }

}
