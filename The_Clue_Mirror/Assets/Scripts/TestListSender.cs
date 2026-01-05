using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public struct TestNetworkDTO
{
    public int firstInt;
    public int secondInt;
}

public class TestListSender : NetworkBehaviour
{
    [SerializeField] bool Button = false;
    private GameObject playerObject;
    public void GetPlayerObject(GameObject playerObject) => this.playerObject = playerObject;
    public void Update()
    {
        if (Button)
        {
            Button = false;
            TestNetworkDTO testNetworkDTO = new TestNetworkDTO
            {
                firstInt = 1,
                secondInt = 20
            };
            playerObject.GetComponent<TestPlayer>().TargetSendInts(testNetworkDTO);
        }
    }

    
}
