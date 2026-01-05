using System.Collections;
using System.Collections.Generic;
using The_Clue.Networking;
using TMPro;
using UnityEngine;

public class Gem : ClientBehaviour
{
    [SerializeField] private TMP_Text _gemText;
    //private void OnEnable()
    //{
    //    _gemText.text = Client.Instance.InventoryManager.Gem.ToString();
    //    Client.Instance.InventoryManager.OnChangeGem += InventoryManager_OnChangeGem;
    //}

    //private void InventoryManager_OnChangeGem(int newGem)
    //{
    //    _gemText.text = newGem.ToString();
    //}

    //private void OnDisable()
    //{
    //    Client.Instance.InventoryManager.OnChangeGem -= InventoryManager_OnChangeGem;
    //}
}
