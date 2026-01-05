using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class AdMobManager : ClientBehaviour
{
    public static AdMobManager Instance { get; private set; }
    [SerializeField] private float _adInterval = 90f;



    private BannerViewController _bannerViewController;
    private InterstitialAdController _interstitialAdController;
    
    public bool consentForUnderAge = false;

    private float _lastAdCallTime;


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
        _bannerViewController = GetComponent<BannerViewController>();
        _interstitialAdController = GetComponent<InterstitialAdController>();
    }
    private void Start()
    {
        SceneManager.sceneLoaded += SceneManager_sceneLoaded;
        InitializeAdMob();
        _lastAdCallTime = Time.time;
    }
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= SceneManager_sceneLoaded;
    }
    private void SceneManager_sceneLoaded(Scene arg0, LoadSceneMode arg1)
    {
        DestroyBannerAd();
    }
    
    public void CheckForInterstitial()
    {
        if (Time.time - _lastAdCallTime < _adInterval)
            return;
        _lastAdCallTime = Time.time;
        ShowInterstitialAd();
    }


    public void InitializeAdMob()
    {

        TagForUnderAgeOfConsent GDPRConsent = consentForUnderAge ? TagForUnderAgeOfConsent.True : TagForUnderAgeOfConsent.False;
        RequestConfiguration requestConfiguration = new RequestConfiguration
        {
            TagForUnderAgeOfConsent = TagForUnderAgeOfConsent.False,
            TagForChildDirectedTreatment = TagForChildDirectedTreatment.False
        };


        MobileAds.SetRequestConfiguration(requestConfiguration);

        MobileAds.Initialize(HandleInitCompleteAction);

    }
    private void HandleInitCompleteAction(InitializationStatus initstatus)
    {
        Debug.Log($"{initstatus}");
        // Callbacks from GoogleMobileAds are not guaranteed to be called on
        // main thread.
        // In this example we use MobileAdsEventExecutor to schedule these calls on
        // the next Update() loop.
        MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            RequestInterstitialAd();
        });
    }
    public void RequestBannerAd() => _bannerViewController.LoadAd();
    public void RequestInterstitialAd() => _interstitialAdController.LoadAd();


    public void ShowInterstitialAd() => _interstitialAdController.ShowAd();

    public void DestroyBannerAd() => _bannerViewController.DestroyAd();
}
