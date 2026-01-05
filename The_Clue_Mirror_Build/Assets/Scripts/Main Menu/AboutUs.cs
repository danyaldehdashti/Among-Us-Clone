using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AboutUs : MonoBehaviour
{
    [Header("Fill These With Links")]
    [SerializeField] private string discordHyperLink;
    [SerializeField] private string instagramHyperLink;
    [SerializeField] private string twitterHyperLink;

    public void OnButtonDiscord()
    {
        Application.OpenURL(discordHyperLink);
    }
    public void OnButtonInstagram()
    {
        Application.OpenURL(instagramHyperLink);
    }
    public void OnButtonTwitter()
    {
        Application.OpenURL(twitterHyperLink);
    }
}
