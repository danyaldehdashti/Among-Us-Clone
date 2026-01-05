using UnityEngine;
using UnityEngine.SceneManagement;

using UnityEngine.Networking.Types;
using System;
//Remove Class Completely
public class AdiveryManager : ClientBehaviour
{
    public static AdiveryManager Instance { get; private set; }
    [Header("Dependency")]
    [SerializeField] private string _app_ID;
    [SerializeField] private string _bannerID;
    [SerializeField] private string _interstitalID;
    [Header("Scene Dependency")]
    [SerializeField] private string _lobbySceneName;
    
    public override void Awake()
    {
        base.Awake();
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else if (Instance != this)
        {
            Debug.Log("Instance already exists, destroying object!");
            Destroy(this);
        }
    }
    private void Start()
    {
        
        InitializeBannerAd();
        PrepareInterstitalAd();
        SceneManager.sceneLoaded += SceneManager_sceneLoaded;
    }

    private void PrepareInterstitalAd() {}

    private void InitializeBannerAd()
    {
        
    }

    private void _bannerAd_OnAdLoaded(object sender, EventArgs e)
    {
        
    }

    private void SceneManager_sceneLoaded(Scene arg0, LoadSceneMode arg1)
    {
        
    }
    private bool CanPassInterstitalAd()
    {
        if (PlayerPrefs.GetInt(Constants.DAILYAD) == 0)
        {
            PlayerPrefs.SetInt(Constants.DAILYAD, 1);
            return true;
        }
        return false;

    }
    public void ShowBannedAd()
    {
       
    }
    public bool ShowInterstitialAd()
    {
        return false;
    }
}
