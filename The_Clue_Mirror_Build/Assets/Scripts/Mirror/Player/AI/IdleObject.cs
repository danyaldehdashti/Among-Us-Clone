using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleObject : MonoBehaviour
{
    public static List<IdleObject> allIdles = new List<IdleObject>();
    private void Awake() => allIdles.Add(this);
    private void OnDestroy() => allIdles.Remove(this);
}
