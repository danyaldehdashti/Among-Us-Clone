using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace The_Clue_Master_Server
{
    class MatchMaker
    {

        public static Queue<int> freePorts = new Queue<int>();

        public static List<MatchRequest> hostRequestList = new List<MatchRequest>();

        public static List<string> matchFindRequestList = new List<string>();

        public static List<Match> matches = new List<Match>();

        public static HashSet<string> matchIDHashSet = new HashSet<string>();

        

        public static void AddHostRequesterToList(int _clientID, string _username, bool _privateMatch)
        {

            for (int i = 0; i < hostRequestList.Count; i++)
            {
                if (hostRequestList[i].username == _username)
                {
                    Logger.StoreLog($"The User {_username} is already in the list For HostRequesting");
                    //Send Something To Tell Client What's wrong
                    return;
                }
            }
            Logger.StoreLog($"the MatchRequest has been stored");
            MatchRequest newMatch = new MatchRequest(_username, _privateMatch);

            newMatch.requestStatus = RequestStatus.fresh;

            hostRequestList.Add(newMatch);
        }

        public static void AssignBuild(int _buildID)
        {
            for (int i = 0; i < hostRequestList.Count; i++)
            {
                if (hostRequestList[i].requestStatus == RequestStatus.processing)
                {
                    hostRequestList[i].requestStatus = RequestStatus.buildHasStarted;

                    Match _match = new Match
                    {
                        buildID = _buildID,
                        privateMatch = hostRequestList[i].privateMatch,
                    };


                    string _hostRequesterUsername = hostRequestList[i].username;
                    if (Server.IsUserOnline(_hostRequesterUsername) == false)
                    {
                        Logger.StoreError($"A Username That Is Now Logged Off, Is Being Proccessed");
                        //Probably Should Kill The Build
                        ServerSend.KillMatch(_buildID);
                        continue;
                    }
                    Server.onlineUsers[_hostRequesterUsername].client.buildID = _buildID;
                    Server.onlineUsers[_hostRequesterUsername].client.clientStatus = ClientMatchStatus.connecting;
                    
                    string _newToken = _match.GetNewToken();

                    var _matchPlayerData = new MatchPlayerData
                    {
                        IsHost = true,
                        Username = _hostRequesterUsername,
                        Token = _newToken,
                        Iat = DateTime.Now
                    };
                    
                    _match.AddHostRequesterInfo(_matchPlayerData);
                    _match.portNumber = freePorts.Dequeue();

                    Logger.StoreLog($"Build {_buildID} has started for client {_hostRequesterUsername}, Sending New Port To build");

                    _match.matchID = GetRandomMatchID();


                    matches.Add(_match);

                    ServerSend.StartBuildForHostRequester(_buildID, _match, _matchPlayerData);
                }
            }
            //Todo: The Build Sent a clientID that is not Present Or Far Off in the Chain
            //Todo: Kill the Build
        }

        public static void AssignPortToMatch(int _buildID, int _portNumber, string _hostRequesterUsername)
        {

            for (int i = 0; i < matches.Count; i++)
            {
                if (matches[i].buildID != _buildID)
                {
                    continue;
                }
                matches[i].portNumber = _portNumber;

                for (int j = 0; j < hostRequestList.Count; j++)
                {
                    if (hostRequestList[j].username == matches[i].hostRequesterData.Username
                        && hostRequestList[j].requestStatus == RequestStatus.buildHasStarted)
                    {
                        hostRequestList[j].requestStatus = RequestStatus.joining;
                        if (Server.IsUserOnline(hostRequestList[j].username) == false)
                        {
                            Logger.StoreError($"A Username That Is Now Logged Off, Is Being Proccessed");
                            ServerSend.KillMatch(_buildID);
                            //Probably Should Kill The Build
                            continue;
                        }

                        int _clientID = Server.onlineUsers[hostRequestList[j].username].client.id;
                        ServerSend.SendMatchInfoAndTokenToClient(_clientID, _portNumber, matches[i].matchID,
                                                            matches[i].hostRequesterData.Token);
                        return;
                    }
                }
                //Todo: There are no hostrequesters with this Stage OR Incorrect BuildID is getting Processed
                //Log This Flow
            }
        }

        public static void CompleteHostRequesterRequest(string _hostRequesterUsername, int _portNumber)
        {

            if (!Server.onlineUsers.ContainsKey(_hostRequesterUsername))
                return;

            for (int i = 0; i < matches.Count; i++)
            {
                if (matches[i].portNumber != _portNumber)
                {
                    continue;
                }
                for (int j = 0; j < hostRequestList.Count; j++)
                {
                    if (hostRequestList[j].username == matches[i].hostRequesterData.Username
                        && hostRequestList[j].requestStatus == RequestStatus.joining
                        && hostRequestList[j].username == _hostRequesterUsername)
                    {
                        matches[i].ValidateHostRequester();
                        hostRequestList[j].requestStatus = RequestStatus.completed;
                        matches[i].readyToJoin = true;
                        if (!Server.onlineUsers.ContainsKey(_hostRequesterUsername))
                        {
                            ServerSend.KillMatch(matches[i].buildID);
                            continue;
                        }
                        Server.onlineUsers[_hostRequesterUsername].client.clientStatus = ClientMatchStatus.connected;

                        Logger.StoreLog($"HostRequester {_hostRequesterUsername} succesfully Joined and Getting Deleted From The List");
                    }
                }
            }
        }

        public static string GetRandomMatchID()
        {
            string _id = string.Empty;
            while (true)
            {
                for (int i = 0; i < 6; i++)
                {
                    Random r = new Random();
                    int random = r.Next(0, 10);
                    _id += (random).ToString();

                }
                if (matchIDHashSet.Contains(_id) == false)
                    break;
            }

            return _id;
        }

        public static void InitializeMatchMakerData()
        {
            for (int i = Constants.PORTNUMBER_STARTING_RANGE; i <= Constants.PORTNUMBER_ENDING_RANGE; i++)
            {
                freePorts.Enqueue(i);

            }
        }
        /// <summary>
        /// This is Getting Called Each Tick, Processing Active Match Requests
        /// </summary>
        public static void ProcessMatchRequests()
        {
            for (int i = 0; i < hostRequestList.Count; i++)
            {

                if (hostRequestList[i].requestStatus == RequestStatus.fresh)
                {

                    hostRequestList[i].requestStatus = RequestStatus.processing;


                    string[] args = new string[3];

                    args[0] = "-MirrorBuild";


                    //Very Important to Seperate the args with a whitespace
                    Process.Start(Constants.HEADLESS_BUILD_PATH, args[0] + " " + args[1]);

                    Logger.StoreLog($"Starting Build for {hostRequestList[i].username}");


                }

                if (hostRequestList[i].requestStatus == RequestStatus.completed)
                {
                    hostRequestList.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// If Someone Is Searching For A Match It's Getting Processed Here
        /// </summary>
        public static void ProcessSearchesForMatch()
        {
            for (int i = 0; i < matchFindRequestList.Count; i++)
            {
                string _username = matchFindRequestList[i];
                if (Server.IsUserOnline(_username) == false)
                    return;

                int _clientID = Server.onlineUsers[_username].client.id;
                if (Server.onlineUsers[_username].client.clientStatus == ClientMatchStatus.searching)
                {
                    if (FindMatchForClient(_username, _clientID) == true)
                    {
                        matchFindRequestList.RemoveAt(i);
                    }
                    else
                    {
                        Server.onlineUsers[_username].client.clientStatus = ClientMatchStatus.notInGame;
                        matchFindRequestList.RemoveAt(i);
                        AddHostRequesterToList(_clientID, _username, false);
                        return;
                    }
                }
            }


        }
        /// <summary>
        /// Join a match with Given Room ID
        /// </summary>
        /// <param name="_matchID"></param>
        /// <param name="_clientID"></param>
        public static void JoinMatchWithRoomID(string _matchID, int _clientID)
        {
            if (Server.clients[_clientID].User == null)
                return;
            string _username = Server.clients[_clientID].User.Username;
            if (Server.IsUserOnline(_username) == false)
                return;
            for (int i = 0; i < matches.Count; i++)
            {
                var _match = matches[i];
                if (_match.matchID != _matchID)
                    continue;
                if (_match.IsAbleToJoinThisMatch())
                {
                    Logger.StoreLog($"A Match with ID of {_matchID} Was Found. Telling client {_clientID} to join...");

                    //Add This Id To Queue Of Joining
                    Server.clients[_clientID].clientStatus = ClientMatchStatus.connecting;
                    Server.clients[_clientID].buildID = _match.buildID;
                    
                    string _newToken = _match.GetNewToken();

                    var _matchPlayerData = new MatchPlayerData
                    {
                        IsHost = false,
                        Username = _username,
                        Token = _newToken,
                        Iat = DateTime.Now
                    };
                    _match.AddPlayerToMatch(_matchPlayerData);
                    ServerSend.SendClientMatchData(_match.buildID, _matchPlayerData);
                    ServerSend.SendMatchInfoAndTokenToClient(_clientID, _match.portNumber, _match.matchID, _newToken);

                    return;
                }

            }
            Logger.StoreLog($"No Match Found with Given Id of : {_matchID}");
            ServerSend.SendMessageToClient(_clientID, Message.NoMatchFoundWithGivenID);
        }
        /// <summary>
        /// Find A Match For The Given Client
        /// </summary>
        /// <param name="_username"></param>
        public static bool FindMatchForClient(string _username, int _clientID)
        {
            for (int i = 0; i < matches.Count; i++)
            {
                if (matches[i].privateMatch)
                    continue;
                if (matches[i].IsAbleToJoinThisMatch())
                {
                    Logger.StoreLog($"A Match with ID of {matches[i].matchID} Was Found. Telling client {_username} to join...");

                    Server.clients[_clientID].clientStatus = ClientMatchStatus.connecting;
                    Server.clients[_clientID].buildID = matches[i].buildID;

                    string _newToken = matches[i].GetNewToken();
                    var _matchPlayerData = new MatchPlayerData
                    {
                        IsHost = false,
                        Username = _username,
                        Token = _newToken,
                        Iat = DateTime.Now
                    };
                    matches[i].AddPlayerToMatch(_matchPlayerData);
                    ServerSend.SendClientMatchData(matches[i].buildID, _matchPlayerData);
                    ServerSend.SendMatchInfoAndTokenToClient(_clientID, matches[i].portNumber, matches[i].matchID,_newToken);
                    return true;
                }
            }
            return false;

        }
        /// <summary>
        /// Validates The Client that joined the build, finalizing the process
        /// </summary>
        /// <param name="_clientID"></param>
        public static void UserJoinedBuild(string _username, int _portNumber)
        {
            
            for (int i = 0; i < matches.Count; i++)
            {
                if (matches[i].portNumber != _portNumber)
                {
                    continue;
                }
                var match = matches[i];
                match.ValidatePlayer(_username);
                if (Server.IsUserOnline(_username) == false)
                {
                    return;
                }
                var _clientID = Server.onlineUsers[_username].client.id;
                Server.clients[_clientID].clientStatus = ClientMatchStatus.connected;
                return;
            }

        }

        /// <summary>
        /// Called When The client Disconnects from the server
        /// Removes The Player from matches, and hostrequestlists, and FindMatchRequests
        /// </summary>
        /// <param name="_clientID"></param>
        public static void RemoveClientFromAllMatches(string _username)
        {
            for (int i = 0; i < matches.Count; i++)
            {
                if (matches[i].hostRequesterData.Username == _username)
                {
                    int _buildID = matches[i].buildID;
                    //Todo: Check If the Game Is In Match if it is don't kill the match
                    if (matches[i].inMatch == false)
                    {
                        ServerSend.KillMatch(_buildID);
                        break;
                    }
                }
                matches[i].RemoveAPlayerFromMatch(_username);

                
            }
            for (int i = 0; i < hostRequestList.Count; i++)
            {
                if (hostRequestList[i].username == _username)
                {
                    hostRequestList.RemoveAt(i);
                    break;
                }
            }

        }

        public static void RemoveClientFromFindMatch(string _username)
        {
            for (int i = 0; i < matchFindRequestList.Count; i++)
            {
                if (matchFindRequestList[i] == _username)
                {
                    matchFindRequestList.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// Called When The Given Build Disconnects from the server, The PortNumber Must Be Freed
        /// </summary>
        /// <param name="_buildID"></param>
        public static void RemoveBuildFromTheMatches(int _buildID)
        {
            for (int i = 0; i < matches.Count; i++)
            {
                if (matches[i].buildID == _buildID)
                {
                    int portNumber = matches[i].portNumber;
                    freePorts.Enqueue(portNumber);
                    string matchID = matches[i].matchID;

                    matches.RemoveAt(i);

                    matchIDHashSet.Remove(matchID);
                    break;
                }
            }
        }

        public static void MatchStarted(int _buildID)
        {
            for (int i = 0; i < matches.Count; i++)
            {
                if (matches[i].buildID == _buildID)
                {
                    matches[i].inMatch = true;
                }
            }
        }


        public static void MatchEnded(int _buildID)
        {
            for (int i = 0; i < matches.Count; i++)
            {
                if (matches[i].buildID == _buildID)
                {
                    string matchID = matches[i].matchID;

                    matches.RemoveAt(i);

                    matchIDHashSet.Remove(matchID);
                }
            }
        }
        public static void MatchReset(int _buildID)
        {
            for (int i = 0; i < matches.Count; i++)
            {
                if (matches[i].buildID == _buildID)
                {
                    matches[i].inMatch = false;
                }
            }
        }
        public static void RemoveClientFromMatch(string _username,int _portNumber)
        {
            foreach (var match in matches)
            {
                if (match.portNumber != _portNumber)
                    continue;
                if(match.IsPlayerInMatch(_username))
                {
                    match.RemoveAPlayerFromMatch(_username);
                    break;
                }

            }
            if (Server.IsUserOnline(_username) == false)
                return;
            Server.ResetClientStatus(_username);
        }
      
        public static void RemoveMatchWithBuildID(int _buildID)
        {

        }


        public static void CheckUsersWhoGotMatchToken()
        {
            foreach (var match in matches)
            {
                var _questionablePlayers = match.GetUncheckedAndInvalidatedPlayers();
                for (int i = 0; i < _questionablePlayers.Count; i++)
                {
                    RemoveClientFromAllMatches(_questionablePlayers[i].Username);
                    if (Server.IsUserOnline(_questionablePlayers[i].Username) == false)
                    {
                        continue;
                    }
                    Server.ResetClientStatus(_questionablePlayers[i].Username);
                }
            }

        }
    }
}
