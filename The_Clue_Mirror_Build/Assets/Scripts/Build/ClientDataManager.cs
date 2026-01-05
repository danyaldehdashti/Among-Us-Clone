using Mirror;
using System;
using System.Collections.Generic;

public class ClientDataManager
{
    private MatchPlayerData hostRequesterData;
    private List<MatchPlayerData> playersData = new List<MatchPlayerData>();
    public void SetHostRequesterData(MatchPlayerData _hostRequesterData)
    {

        hostRequesterData = _hostRequesterData;
        playersData.Add(hostRequesterData);
    }
    public void AddNewPlayerData(MatchPlayerData _matchPlayerData) => playersData.Add(_matchPlayerData);
    public string GetHostRequesterUsername()
    {

        return hostRequesterData.Username;
    }

    public string GetUsernameByToken(string token)
    {
        if(hostRequesterData.Token == token) 
            return hostRequesterData.Username;
        for (int i = 0; i < playersData.Count; i++)
        {
            if (playersData[i].Token == token)
            {
                return playersData[i].Username;
            }
        }
        return string.Empty;
    }
    public bool ValidateToken(string token)
    {
        if (((MyNetworkManager)NetworkManager.singleton).testScene == true) return true;
        if(hostRequesterData.Token == token)
        {
            return true;
        }
        for (int i = 0; i < playersData.Count; i++)
        {
            if (playersData[i].Token == token) 
            {
                return true;
            }
        }
        return false;
    }

    public bool IsUserHostRequester(string username)
    {
        if (hostRequesterData.Username == username)
            return true;
        return false;
    }
    public List<string> UsersWhoNeedToLeave()
    {
        List<string> listOfUsers = new List<string>();
        for (int i = 0; i < playersData.Count; i++)
        {
            if (playersData[i].IsLeftMessageSent == false)
            {
                listOfUsers.Add(playersData[i].Username);
            }
        }
        return listOfUsers;
    }
    public void UserIsLeaving(string username)
    {
        if(hostRequesterData.Username == username)
        {
            hostRequesterData.IsLeftMessageSent = true;
        }
        for (int i = 0; i < playersData.Count; i++)
        {
            if (playersData[i].Username == username)
            {
                playersData[i].IsLeftMessageSent = true;
            }
        }
    }
}
public class MatchPlayerData
{
    public string Username { get; set; }
    public string Token { get; set; }
    public bool IsHost { get; set; }

    public bool IsLeftMessageSent { get; set; } = false;
}