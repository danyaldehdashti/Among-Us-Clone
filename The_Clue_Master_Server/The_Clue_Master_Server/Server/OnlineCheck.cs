using System;
using System.Collections.Generic;
using System.Text;

namespace The_Clue_Master_Server
{
    /// <summary>
    /// This Class Is For Checking if a client is truly online or not, 
    /// </summary>
    class OnlineClientCheckData
    {
        public Client client;
        public DateTime lastResponse;
        public float timeToCheck = 120000f;
        public bool checking = false;
        public float timeToDisconnect = 20000f; 
    }
    class OnlineCheck
    {
        private const int timeToCheck = 120;
        private const int timeToDisconnect = 20;
        static List<OnlineClientCheckData> onlineClientChecks = new List<OnlineClientCheckData>();
        
        public static void AddNewClientToChecks(Client _client)
        {
            OnlineClientCheckData newOnlineClientCheck = new OnlineClientCheckData
            {
                client = _client,
                lastResponse = DateTime.Now,
                checking = false
            };
            onlineClientChecks.Add(newOnlineClientCheck);
        }
        public static void UpdateClientLastResponseTime(Client _client)
        {
            for (int i = 0; i < onlineClientChecks.Count; i++)
            {
                if (onlineClientChecks[i].client == _client)
                {
                    onlineClientChecks[i].lastResponse = DateTime.Now;
                    onlineClientChecks[i].checking = false;
                    return;
                }
            }
        }
        public static void RemoveClientFromChecks(Client _client)
        {
            for (int i = 0; i < onlineClientChecks.Count; i++)
            {
                if(onlineClientChecks[i].client == _client)
                {
                    onlineClientChecks.RemoveAt(i);
                    return;
                }
            }
        }
        public static void PerformTimeCheck()
        {
            for (int i = 0; i < onlineClientChecks.Count; i++)
            {
                if(onlineClientChecks[i].checking == false)
                {
                    var lastResponsePlusTimeToCheck = onlineClientChecks[i].lastResponse.AddSeconds(timeToCheck);
                    
                    if (DateTime.Compare(lastResponsePlusTimeToCheck, DateTime.Now) < 0)
                    {

                        onlineClientChecks[i].checking = true;
                        int _clientID = onlineClientChecks[i].client.id;
                        ServerSend.SendMessageToClient(_clientID, Message.OnlineClientCheck);
                    }
                }
                else
                {
                    var lastResponsePlustTimeToDisconnect = onlineClientChecks[i].lastResponse.AddSeconds(timeToCheck + timeToDisconnect);
                    if(DateTime.Compare(lastResponsePlustTimeToDisconnect,DateTime.Now)<0)
                    {
                        onlineClientChecks[i].client.Disconnect();
                    }
                }
            }
        }
    }
}
