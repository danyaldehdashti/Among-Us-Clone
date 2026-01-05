using GoogleMobileAds.Api;
using System;
using UnityEngine;
/// <summary>
/// Demonstrates how to use Google Mobile Ads interstitial ads.
/// </summary>
[AddComponentMenu("GoogleMobileAds/Samples/InterstitialAdController")]
public class InterstitialAdController : ClientBehaviour
{
    public override void Awake()
    {
        base.Awake();
    }

    // These ad units are configured to always serve test ads.
#if UNITY_ANDROID
    [SerializeField] private string _adUnitId = "ca-app-pub-3940256099942544/1033173712";
#elif UNITY_IPHONE
    private const string _adUnitId = "ca-app-pub-3940256099942544/4411468910";
#else
    private const string _adUnitId = "unused";
#endif

    private InterstitialAd _interstitialAd;
    private bool _isShown = false;
    private bool _isLoaded = false;
    /// <summary>
    /// Loads the ad.
    /// </summary>
    public void LoadAd()
    {
        //Ad is loaded yet it's not shown, wait for a Show Call
        if (_isLoaded && _isShown == false)
            return;
        // Clean up the old ad before loading a new one.
        if (_interstitialAd != null)
        {
            DestroyAd();
        }
        _isShown = false;
        _isLoaded = false;
        Debug.Log("Loading interstitial ad.");

        // Create our request used to load the ad.
        var adRequest = new AdRequest();

        // Send the request to load the ad.
        InterstitialAd.Load(_adUnitId, adRequest, (InterstitialAd ad, LoadAdError error) =>
        {
            // If the operation failed with a reason.
            if (error != null)
            {
                Debug.LogError("Interstitial ad failed to load an ad with error : " + error);
                return;
            }
            // If the operation failed for unknown reasons.
            // This is an unexpected error, please report this bug if it happens.
            if (ad == null)
            {
                Debug.LogError("Unexpected error: Interstitial load event fired with null ad and null error.");
                return;
            }

            // The operation completed successfully.
            Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());
            _interstitialAd = ad;
            _isLoaded = true;
            // Register to ad events to extend functionality.
            RegisterEventHandlers(ad);


        });
    }

    /// <summary>
    /// Shows the ad.
    /// </summary>
    public void ShowAd()
    {
        if (_interstitialAd != null && _interstitialAd.CanShowAd())
        {
            Debug.Log("Showing interstitial ad.");
            _interstitialAd.Show();
        }
        else
        {
            Debug.LogError("Interstitial ad is not ready yet.");
        }


    }

    /// <summary>
    /// Destroys the ad.
    /// </summary>
    public void DestroyAd()
    {
        if (_interstitialAd != null)
        {
            Debug.Log("Destroying interstitial ad.");
            _interstitialAd.Destroy();
            _interstitialAd = null;
        }


    }

    /// <summary>
    /// Logs the ResponseInfo.
    /// </summary>
    public void LogResponseInfo()
    {
        if (_interstitialAd != null)
        {
            var responseInfo = _interstitialAd.GetResponseInfo();
            UnityEngine.Debug.Log(responseInfo);
        }
    }

    private void RegisterEventHandlers(InterstitialAd ad)
    {
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Interstitial ad failed to open full screen content with error : "
                + error);
        };
        ad.OnAdFullScreenContentClosed += () =>
        {
            _isShown = true;
            LoadAd();
        };

    }


}