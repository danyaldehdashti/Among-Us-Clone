using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClientAuthenticator : MonoBehaviour
{
    public Dictionary<int, ClientAuthentication> InGameIdToAuthentication = new Dictionary<int, ClientAuthentication>();
    public void HandleNewClient(int id,string token)
    {
        if (InGameIdToAuthentication.ContainsKey(id)) return;
        var newClientAuthentication = new ClientAuthentication
        {
            authenticationStatus = AuthenticationStatus.requestedInfo,
            token = token,
            clientData = null
        };

        InGameIdToAuthentication.Add(id, newClientAuthentication);
        BuildSend.FetchClientData(id,token);
    }
    public void ClientLeaving(int _clientIdInGame)
    {
        if (!InGameIdToAuthentication.ContainsKey(_clientIdInGame)) return;
        InGameIdToAuthentication.Remove(_clientIdInGame);
    }
    public void ClientAuthenticationFailure(int _clientIdInGame)
    {
        InGameIdToAuthentication.Remove(_clientIdInGame);
        ((MyNetworkManager)NetworkManager.singleton).ExitGame(_clientIdInGame);
    }
}
