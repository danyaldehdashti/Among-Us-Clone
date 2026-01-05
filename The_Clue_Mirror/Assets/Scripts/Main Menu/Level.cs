using System.Collections;
using System.Collections.Generic;
using The_Clue.Networking;
using TMPro;
using UnityEngine;

public class Level : ClientBehaviour
{
    [SerializeField] private TMP_Text _levelText;
    //private void OnEnable()
    //{
    //    _levelText.text = Client.Instance.InventoryManager.Level.ToString();
    //    Client.Instance.InventoryManager.OnChangeLevel += InventoryManager_OnChangeLevel;
    //}

    //private void InventoryManager_OnChangeLevel(int newLevel)
    //{
    //    _levelText.text = newLevel.ToString();
    //}

    //private void OnDisable()
    //{
    //    Client.Instance.InventoryManager.OnChangeLevel -= InventoryManager_OnChangeLevel;
    //}
}
