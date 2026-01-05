using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireManager : MonoBehaviour
{
    [Header("Dependency")]
    
    [SerializeField] private GameObject taskDone;

    [SerializeField] private GameObject miniGame;
    
    [SerializeField] private GameObject water;

    [SerializeField] private GameObject offFire;
    
    public void CloseMinIGame()
    {
        Destroy(miniGame);
        NetworkClient.localPlayer.gameObject.GetComponent<CharacterUIHandler>().ActivateCanvas();
    }

    public void GamaIsDone()
    {
        water.SetActive(false);
        
        
        offFire.SetActive(true);
        
        
        taskDone.SetActive(true);

        NetworkClient.localPlayer.gameObject.GetComponent<TaskHandlerBehaviour>().DefuseBombDone();
        NetworkClient.localPlayer.gameObject.GetComponent<CharacterUIHandler>().DeactivateDefuseBombButton();
        Invoke(nameof(CloseMinIGame), 3f);

    }
}
