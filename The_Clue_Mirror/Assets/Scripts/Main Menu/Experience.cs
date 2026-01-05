using System.Collections;
using System.Collections.Generic;
using The_Clue.Networking;
using TMPro;
using UnityEngine;

public class Experience : ClientBehaviour
{
    [SerializeField] private TMP_Text _experienceText;
    //private void OnEnable()
    //{
    //    _experienceText.text = Client.Instance.InventoryManager.Experience.ToString();
    //    Client.Instance.InventoryManager.OnChangeExperience += InventoryManager_OnChangeExperience;
    //}

    //private void InventoryManager_OnChangeExperience(int newExperience)
    //{
    //    _experienceText.text = newExperience.ToString();
    //}

    //private void OnDisable()
    //{
    //    Client.Instance.InventoryManager.OnChangeExperience -= InventoryManager_OnChangeExperience;
    //}
}
