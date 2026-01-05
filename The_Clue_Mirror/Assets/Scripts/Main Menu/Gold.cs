using System.Collections;
using System.Collections.Generic;
using The_Clue.Networking;
using TMPro;
using UnityEngine;

public class Gold : ClientBehaviour
{
    [SerializeField] private TMP_Text _goldText;
    //private void OnEnable()
    //{
    //    _goldText.text = Client.Instance.InventoryManager.Gold.ToString();
    //    Client.Instance.InventoryManager.OnChangeGold += InventoryManager_OnChangeGold;
    //}

    //private void InventoryManager_OnChangeGold(int newGold)
    //{
    //    _goldText.text = newGold.ToString();
    //}

    //private void OnDisable()
    //{
    //    Client.Instance.InventoryManager.OnChangeGold -= InventoryManager_OnChangeGold;
    //}
}
