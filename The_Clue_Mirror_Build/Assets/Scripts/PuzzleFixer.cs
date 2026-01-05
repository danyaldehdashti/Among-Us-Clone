using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
/// <summary>
/// This Script is a band aid because this minigame has a lot of shit to deal with
/// </summary>
public class PuzzleFixer : MonoBehaviour
{

    void Start()
    {
        transform.parent = null;
    }
    private void Update()
    {
        transform.position = new Vector3(NetworkClient.localPlayer.gameObject.transform.position.x,
                                            NetworkClient.localPlayer.gameObject.transform.position.y,
                                            transform.position.z);
    }


}
