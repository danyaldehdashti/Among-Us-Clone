using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum PushNotificationTimeValues
{
    daily,
    day3,
    week1,
    week2,
    month1
}
[CreateAssetMenu(fileName = "New PushNotificationRule", menuName = "PushNotificationRule")]
public class PushNotificationRule : ScriptableObject
{
    public int id;
    public string title;
    public string text;

    public PushNotificationTimeValues pushNotificationTimeValues;
}
