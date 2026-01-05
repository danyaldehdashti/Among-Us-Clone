using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GuestBookUI : MonoBehaviour
{
    [Header("Dependency (Sprites)")]
    [SerializeField] private Sprite aliveSprite;
    [SerializeField] private Sprite deadSprite;
    [SerializeField] private List<Sprite> characterPortraitsSprites;

    [Header("Dependency UI Stuff")]
    [SerializeField] private List<Image> characterPortraits;
    [SerializeField] private List<Image> deadOrAliveNotification;

    public void InitializeGuestBook(List<GuestBookInfo> guestBookInfos)
    {
        for (int i = 0; i < characterPortraits.Count; i++)
        {
            characterPortraits[i].gameObject.SetActive(false);
            deadOrAliveNotification[i].gameObject.SetActive(false);
        }
        for (int i = 0; i < guestBookInfos.Count; i++)
        {
            characterPortraits[i].gameObject.SetActive(true);
            deadOrAliveNotification[i].gameObject.SetActive(true);
            characterPortraits[i].sprite = characterPortraitsSprites[guestBookInfos[i].characterCode];
            deadOrAliveNotification[i].sprite = guestBookInfos[i].isDead ? deadSprite : aliveSprite;
        }
    }

    public void OnButtonCloseGuestBook()
    {
        Destroy(gameObject);
    }
}
