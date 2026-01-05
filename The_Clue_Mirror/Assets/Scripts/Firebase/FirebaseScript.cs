using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_ANDROID
//using Firebase;
//using Firebase.Analytics;
#endif
public class FirebaseScript : ClientBehaviour
{
#if UNITY_ANDROID
    //private FirebaseApp app;
#endif

    public static FirebaseScript Instance { get; private set; }

    public override void Awake()
    {
        base.Awake();
        if(Instance== null )
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
#if UNITY_ANDROID
        //FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        //{
        //    var dependencyStatus = task.Result;
        //    if (dependencyStatus == DependencyStatus.Available)
        //    {
        //        app = FirebaseApp.DefaultInstance;
        //        FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
        //        FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventAppOpen);

        //        // Create and hold a reference to your FirebaseApp,
        //        // where app is a Firebase.FirebaseApp property of your application class.


        //        // Set a flag here to indicate whether Firebase is ready to use by your app.
        //    }
        //    else
        //    {
        //        UnityEngine.Debug.LogError(System.String.Format(
        //          "Could not resolve all Firebase dependencies: {0}", dependencyStatus));
        //        // Firebase Unity SDK is not safe to use here.
        //    }
        //});
#endif
    }

    // Update is called once per frame
    void Update()
    {

    }
}