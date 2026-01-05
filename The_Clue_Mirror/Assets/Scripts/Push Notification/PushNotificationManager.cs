using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
#if UNITY_ANDROID
//using Unity.Notifications.Android;
#endif
public class PushNotificationManager : ClientBehaviour
{
    public static PushNotificationManager instance;
    [SerializeField] private List<PushNotificationRule> pushNotificationRules;

    [SerializeField] private string channelID;

    public override void Awake()
    {
        base.Awake();
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
        else if (instance != this)
        {
            Debug.Log("Instance already exists, destroying object!");
            Destroy(this);
        }
    }
    #if UNITY_ANDROID
    //public void Start()
    //{
    //    var channel = new AndroidNotificationChannel()
    //    {
    //        Id = channelID,
    //        Name = "Secret Of The Mansion Notification Channel",
    //        Importance = Importance.Default,
    //        Description = "DailyPullAndReminders",
    //    };
    //    AndroidNotificationCenter.RegisterNotificationChannel(channel);
    //    ClearAllNotifications();
    //    SendNotifications();
    //}

    //private void SendNotifications()
    //{
    //    foreach (var pushNotification in pushNotificationRules)
    //    {

    //        if (pushNotification.pushNotificationTimeValues == PushNotificationTimeValues.daily)
    //            if (DateTime.Now.Hour == 18) continue;

    //        DateTime fireTime = GetDateTimeValue(pushNotification);

    //        var notification = new AndroidNotification
    //        {
    //            Title = pushNotification.title,
    //            Text = pushNotification.text,
    //            FireTime = fireTime
    //        };
    //        AndroidNotificationCenter.SendNotificationWithExplicitID(notification, channelID, pushNotification.id);
    //    }
    //}

    //private void ClearAllNotifications()
    //{
    //    AndroidNotificationCenter.CancelAllNotifications();
    //    foreach (var pushNotification in pushNotificationRules)
    //    {
    //        var notificationStatus = AndroidNotificationCenter.CheckScheduledNotificationStatus(pushNotification.id);
    //        if (notificationStatus == NotificationStatus.Scheduled)
    //        {
    //            AndroidNotificationCenter.CancelScheduledNotification(pushNotification.id);
    //        }

    //    }
    //}

    //private static DateTime GetDateTimeValue(PushNotificationRule pushNotification)
    //{
    //    DateTime fireTime = DateTime.Today;
    //    switch (pushNotification.pushNotificationTimeValues)
    //    {
    //        case PushNotificationTimeValues.daily:
    //            fireTime = DateTime.Today.AddHours(18);
    //            break;
    //        case PushNotificationTimeValues.day3:
    //            fireTime = DateTime.Now.AddDays(3);
    //            break;
    //        case PushNotificationTimeValues.week1:
    //            fireTime = DateTime.Now.AddDays(7);
    //            break;
    //        case PushNotificationTimeValues.week2:
    //            fireTime = DateTime.Now.AddDays(14);
    //            break;
    //        case PushNotificationTimeValues.month1:
    //            fireTime = DateTime.Now.AddDays(30);
    //            break;

    //    }

    //    return fireTime;
    //}
#endif
}

