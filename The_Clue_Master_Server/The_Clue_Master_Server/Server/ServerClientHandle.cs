using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace The_Clue_Master_Server
{
    class ServerClientHandle
    {

        /// <summary>
        /// Welcome Received From Client, Validating ClientID
        /// </summary>
        /// <param name="_fromClient"></param>
        /// <param name="_packet"></param>
        public static async Task WelcomeReceivedClient(int _fromClient, Packet _packet)
        {
            int _clientIdCheck = _packet.ReadInt();

            Logger.StoreLog($"{Server.clients[_fromClient].tcp.socket.Client.RemoteEndPoint} connected successfully and is now client {_fromClient}.");
            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreLog($"Player (ID: {_fromClient}) has assumed the wrong client ID ({_clientIdCheck})!");
            }
            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);
        }
        /// <summary>
        /// Receiving A SignIn With User Data 
        /// Last Clean Up 3/22/22
        /// </summary>
        /// <param name="_fromClient"></param>
        /// <param name="_packet"></param>
        public static async Task HandleSignUpRequest(int _fromClient, Packet _packet)
        {
            int _clientIdCheck = _packet.ReadInt();

            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }
            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);
            //Todo: Check If They Already Have a User
            string _username = _packet.ReadString();
            string _regExPattern = @"^[A-Z|a-z][A-Za-z|0-9|_]{2,19}$";
            //This doesn't need any Error handling, the packets that are sent without 
            //Regex from client means they're sending the packets NOT from the unity Instance
            try
            {
                if (!Regex.IsMatch(_username, _regExPattern)) return;
            }
            catch (RegexMatchTimeoutException e) { return; }

            string _email = _packet.ReadString();
            string _password = _packet.ReadString();
            bool _isRememberedOnDevice = _packet.ReadBool();

            User _userLoadedFromDatabaseByUsername = await Task.Run(() => MongoCRUD.LoadRecordByUser<User>(Constants.USERS_TABLE, _username));
            User _userLoadedFromDatabaseByEmail = await Task.Run(() => MongoCRUD.LoadRecordByEmail<User>(Constants.USERS_TABLE, _email));
            if (_userLoadedFromDatabaseByUsername != null || _userLoadedFromDatabaseByEmail != null)
            {
                ErrorHandleForDuplicateUser(_fromClient, _username, _email, _userLoadedFromDatabaseByUsername, _userLoadedFromDatabaseByEmail);
                return;
            }

            var user = await InsertNewUserToDatabase(_fromClient, _username, _email, _password);
            Server.clients[_fromClient].isLoggedIn = true;

            Server.clients[_fromClient].User = user;
            OnlineUserData newOnlineUserData = new OnlineUserData
            {
                client = Server.clients[_fromClient],
                ipAddress = (IPEndPoint)Server.clients[_fromClient].tcp.socket.Client.RemoteEndPoint
            };
            Server.onlineUsers.Add(user.Username, newOnlineUserData);

            if (_isRememberedOnDevice == false)
            {
                ServerSend.UserSuccessfullySignedUp(_fromClient, string.Empty);
                return;
            }
            string _authenticationToken = AuthenticationHandler.GetAccessToken(user.Username);
            Console.WriteLine($"Writing To Dictionary {_authenticationToken}");
            Server.clients[_fromClient].User.AuthenticationToken = _authenticationToken;
            ServerSend.UserSuccessfullySignedUp(_fromClient, _authenticationToken);

        }
        /// <summary>
        /// Why This Function Loads So Many Data?
        /// </summary>
        /// <param name="_fromClient"></param>
        /// <param name="_username"></param>
        /// <param name="_email"></param>
        /// <param name="_userLoadedFromDatabaseByUsername"></param>
        /// <param name="_userLoadedFromDatabaseByEmail"></param>
        private static void ErrorHandleForDuplicateUser(int _fromClient, string _username, string _email, User _userLoadedFromDatabaseByUsername, User _userLoadedFromDatabaseByEmail)
        {
            if (_userLoadedFromDatabaseByUsername != null)
            {
                Logger.StoreLog($"There's already a user with the name of {_username}");

                ServerSend.SendMessageToClient(_fromClient, Message.SignUpFailureRepeatedName);
            }
            else if (_userLoadedFromDatabaseByEmail != null)
            {
                Logger.StoreLog($"There's already a user with the email of {_email}");

                ServerSend.SendMessageToClient(_fromClient, Message.SignUpFailureRepeatedEmail);
            }
        }

        private static async Task<User> InsertNewUserToDatabase(int _fromClient, string _username, string _email, string _decryptedPassword)
        {
            string _hashedPassword = PasswordHashing.HashSaltPassword(_decryptedPassword);

            User user = new User
            {
                Username = _username,
                Password = _hashedPassword,
                Email = _email
            };

            await Task.Run(() => MongoCRUD.InsertRecord(Constants.USERS_TABLE, user));

            return user;

        }
        public static async Task HandleSignInRequestByAuthToken(int _fromClient, Packet _packet)
        {
            int _clientIdCheck = _packet.ReadInt();

            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }
            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);
            if (Server.clients[_fromClient].isLoggedIn == true)
            {
                //Something Wrong Happened Or a malicious User Is trying to do shit
                return;
            }
            string _authToken = _packet.ReadString();
            
            if (_authToken == null || _authToken.Length == 0)
            {
                ServerSend.SendMessageToClient(_fromClient, Message.LoginWithTokenFailed);
                return;
            }//For Whatever Reason the authentication failed, just tell client to login
            if (!AuthenticationHandler.ValidateToken(_authToken))
            {
                ServerSend.SendMessageToClient(_fromClient, Message.LoginWithTokenFailed);
                return;
            }
            
            string _userName = AuthenticationHandler.GetUsernameWithToken(_authToken);
            User _user = await Task.Run(() => MongoCRUD.LoadRecordByUser<User>(Constants.USERS_TABLE, _userName));
            

            _user.AuthenticationToken = AuthenticationHandler.GetAccessToken(_userName);
            Server.clients[_fromClient].isLoggedIn = true;

            Server.clients[_fromClient].User = _user;
            OnlineUserData newOnlineUserData = new OnlineUserData
            {
                client = Server.clients[_fromClient],
                ipAddress = (IPEndPoint)Server.clients[_fromClient].tcp.socket.Client.RemoteEndPoint
            };
            Server.onlineUsers.Add(_user.Username, newOnlineUserData);
            ServerSend.UserSuccessfullySignedIn(_fromClient, _user.AuthenticationToken);
        }
        /// <summary>
        /// Handles SignIn Request
        /// Last Clean Up 3/22/22
        /// </summary>
        /// <param name="_fromClient"></param>
        /// <param name="_packet"></param>
        public static async Task HandleSignInRequest(int _fromClient, Packet _packet)
        {
            int _clientIdCheck = _packet.ReadInt();

            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }
            if (Server.clients[_fromClient].isLoggedIn == true)
            {
                //Something Wrong Happened Or a malicious User Is trying to do shit
                return;
            }
            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);

            string _username = _packet.ReadString();
            string _password = _packet.ReadString();
            bool _isRememberedOnDevice = _packet.ReadBool();

            User user = await Task.Run(() => MongoCRUD.LoadRecordByUser<User>(Constants.USERS_TABLE, _username));
            if (user == null)
            {
                ServerSend.SendMessageToClient(_fromClient, Message.LoginFailureNoUserFoundWithGivenInfo);
                return;
            }
            if (!PasswordHashing.CheckPassword(user.Password, _password))
            {
                ServerSend.SendMessageToClient(_fromClient, Message.LoginFailureWrongCredentials);
                return;
            }
            Server.clients[_fromClient].isLoggedIn = true;
            Server.clients[_fromClient].User = user;
            //Check If the user is already online with this account
            if (Server.onlineUsers.ContainsKey(user.Username))
            {
                var IpFromDictionary = Server.onlineUsers[user.Username].ipAddress;
                var newIP = (IPEndPoint)Server.clients[_fromClient].tcp.socket.Client.RemoteEndPoint;
                //This Is removed, I don't know how to implement account theft protection, and this is an F2P game without any monetization
                //So this will stay removed for now
                //if (IpFromDictionary.Address != newIP.Address)
                //{
                //    ServerSend.SendMessageToClient(_fromClient, Message.LoginFailureDuplicateLogin);
                //    return;
                //}//Change This
            }
            OnlineUserData newOnlineUserData = new OnlineUserData
            {
                client = Server.clients[_fromClient],
                ipAddress = (IPEndPoint)Server.clients[_fromClient].tcp.socket.Client.RemoteEndPoint
            };
            //the ifs here are referencing removal of account theft protection, we just let them in for now
            if (Server.onlineUsers.ContainsKey(user.Username))
                Server.onlineUsers[user.Username] = newOnlineUserData;
            else
                Server.onlineUsers.Add(user.Username, newOnlineUserData);
            if (_isRememberedOnDevice == false)
            {
                ServerSend.UserSuccessfullySignedIn(_fromClient, string.Empty);
                return;
            }
            string _authenticationToken = AuthenticationHandler.GetAccessToken(user.Username);
            Server.clients[_fromClient].User.AuthenticationToken = _authenticationToken;
            ServerSend.UserSuccessfullySignedIn(_fromClient, _authenticationToken);

        }


        /// <summary>
        /// 
        /// Handles The Initial Password Reset Request
        /// Sends an email containing a 5 digit code to later reset the password
        /// </summary>
        /// <param name="_fromClient"></param>
        /// <param name="_packet"></param>
        /// <returns></returns>
        public static async Task ClientPasswordResetRequest(int _fromClient, Packet _packet)
        {
            Logger.StoreLog($"Password Reset Request is being read");

            int _clientIdCheck = _packet.ReadInt();
            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }
            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);

            Logger.StoreLog($"Client {_fromClient} reqeusted to change Their Password");
            string _email = _packet.ReadString();
            User _user = await Task.Run(() => MongoCRUD.LoadRecordByEmail<User>(Constants.USERS_TABLE, _email));
            if (_user == null)
            {
                ServerSend.SendMessageToClient(_fromClient, Message.NoUserWithEmailInTheDatabase);
                return;
            }
            var _passwordRecoveryID = string.Empty;
            while (true)
            {
                var _newPasswordRecoveryCode = SMTP.GetRandomPasswordRecoveryID();
                if(!Server.passwordRequestsUsers.ContainsKey(_newPasswordRecoveryCode)) 
                {
                    _passwordRecoveryID = _newPasswordRecoveryCode;
                    break;
                }
            }
            bool _mailSent= await SMTP.SendPasswordRecoveryAsync(_fromClient, _passwordRecoveryID, _email);
            //The Function Returns empty string if SMTP fails to send the email
            if (_mailSent == false)
            {
                ServerSend.SendMessageToClient(_fromClient, Message.ResetPasswordEmailFailure);
                return;
            }

            Server.passwordRequestsUsers.Add(_passwordRecoveryID, new PasswordRequestInfo { Email = _email, IAT = DateTime.Now});
            ServerSend.SendMessageToClient(_fromClient, Message.ResetPasswordEmailSent);


        }
        /// <summary>
        /// Incomplete Function
        /// Finalizes The Password Reset Request, Updates The Password
        /// </summary>
        /// <param name="_fromClient"></param>
        /// <param name="_packet"></param>
        /// <returns></returns>
        public static async Task ClientPasswordRequestFinalization(int _fromClient, Packet _packet)
        {
            int _clientIdCheck = _packet.ReadInt();

            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }
            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);

            string _password = _packet.ReadString();
            string _passwordRecoveryID = _packet.ReadString();


            if (!Server.passwordRequestsUsers.ContainsKey(_passwordRecoveryID))
            {
                ServerSend.SendMessageToClient(_fromClient, Message.ResetPasswordValueMismatch);
                return;
            }
            string _email = Server.passwordRequestsUsers[_passwordRecoveryID].Email;
            User user = await Task.Run(() => MongoCRUD.LoadRecordByEmail<User>(Constants.USERS_TABLE, _email));
            user.Password = PasswordHashing.HashSaltPassword(_password);
            await Task.Run(() => MongoCRUD.UpsertRecord<User>(Constants.USERS_TABLE, user.Id, user));
            Server.passwordRequestsUsers.Remove(_passwordRecoveryID);
            ServerSend.SendMessageToClient(_fromClient, Message.ResetPasswordSuccesful);
            

        }

        /// <summary>
        /// Receiving A HostRequest From a client, Starts a Build With Given Parameters
        /// In The Function in MatchMaker Checks If they have already requested for a match
        /// </summary>
        /// <param name="_fromClient"></param>
        /// <param name="_packet"></param>
        public static async Task HostRequestReceived(int _fromClient, Packet _packet)
        {
            int _clientIdCheck = _packet.ReadInt();

            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }
            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);

            bool _privateMatch = _packet.ReadBool();

            Logger.StoreLog($"Client {_fromClient} Requested a Match. Putting it In Requsters");
            if (Server.clients[_fromClient].User == null)
            {
                Logger.StoreError($"a client that is not logged in trying to request a match");
                return;
            }
            string _username = Server.clients[_fromClient].User.Username;

            MatchMaker.AddHostRequesterToList(_fromClient, _username, _privateMatch);

        }


        /// <summary>
        /// Requesting TO join a Game from Client
        /// Check If They're Already In a Match or connecting
        /// </summary>
        /// <param name="_fromClient"></param>
        /// <param name="_packet"></param>
        public static async Task JoinRoomWithMatchIDReceived(int _fromClient, Packet _packet)
        {
            int _clientIdCheck = _packet.ReadInt();
            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }
            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);
            ClientMatchStatus _clientMatchStatus = Server.clients[_fromClient].clientStatus;
            if (_clientMatchStatus != ClientMatchStatus.notInGame)
            {
                //Something Is Wrong With This Request Refuse To Accept
                return;
            }
            string _matchID = _packet.ReadString();

            Logger.StoreLog($"Join Request Received From client {_fromClient} requesting to join Match with ID of {_matchID}");

            MatchMaker.JoinMatchWithRoomID(_matchID, _fromClient);
        }

        /// <summary>
        /// Finding a Game For Client
        /// </summary>
        /// <param name="_fromClient"></param>
        /// <param name="_packet"></param>
        public static async Task FindGame(int _fromClient, Packet _packet)
        {

            int _clientIdCheck = _packet.ReadInt();
            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }
            ClientMatchStatus _clientMatchStatus = Server.clients[_fromClient].clientStatus;
            if (_clientMatchStatus != ClientMatchStatus.notInGame)
            {
                //Something Is Wrong With This Request Refuse To Accept
                return;
            }
            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);

            Logger.StoreLog($"Client {_fromClient} requested to find a match, Searching for Match");

            Server.clients[_fromClient].clientStatus = ClientMatchStatus.searching;

            if (Server.clients[_fromClient].User == null)
                return;
            string _username = Server.clients[_fromClient].User.Username;

            if (Server.IsUserOnline(_username) == false)
                return;

            if (MatchMaker.matchFindRequestList.Contains(_username))
                return;

            
            MatchMaker.matchFindRequestList.Add(_username);
        }

        /// <summary>
        /// Gets Called When The Client Cancels The Search For Match
        /// </summary>
        /// <param name="_fromClient"></param>
        /// <param name="_packet"></param>
        public static async Task CancelSearch(int _fromClient, Packet _packet)
        {

            int _clientIdCheck = _packet.ReadInt();
            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }
            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);
            Logger.StoreLog($"Client {_fromClient} Is Cancelling Their Search For Game");

            if (Server.clients[_fromClient].clientStatus == ClientMatchStatus.searching)
            {
                Server.clients[_fromClient].clientStatus = ClientMatchStatus.notInGame;
            }
        }

        public static async Task ProcessFriendRequest(int _fromClient, Packet _packet)
        {
            int _clientIdCheck = _packet.ReadInt();
            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }
            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);

            string _matchID = _packet.ReadString();
            ///Complete This Function
            Client _friendRequester = Server.clients[_fromClient];

        }

        public static async Task UpdateOnlineCheck(int _fromClient, Packet _packet)
        {
            int _clientIdCheck = _packet.ReadInt();
            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }
            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);
        }

        public static async Task ReportPlayer(int _fromClient, Packet _packet)
        {
            int _clientIdCheck = _packet.ReadInt();
            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }
            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);

            string _reportedPlayer = _packet.ReadString();

            ReportCause _reportCause = (ReportCause)_packet.ReadShort();

            User _user = await Task.Run(() => MongoCRUD.LoadRecordByUser<User>(Constants.USERS_TABLE, _reportedPlayer));
            if (_user.UserReport == null)
            {
                var newUserReport = new UserReport
                {
                    LanguageReport = 0,
                    NameReport = 0
                };
                _user.UserReport = newUserReport;
            }
            switch (_reportCause)
            {
                case ReportCause.BadName:
                    _user.UserReport.NameReport++;
                    break;
                case ReportCause.BadLanguage:
                    _user.UserReport.LanguageReport++;
                    break;
            }
            await Task.Run(() => MongoCRUD.UpsertRecord<User>(Constants.USERS_TABLE, _user.Id, _user));

        }
        public static async Task LogOutRequest(int _fromClient, Packet _packet)
        {
            int _clientIdCheck = _packet.ReadInt();
            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }

            string _username = Server.clients[_fromClient].User.Username;
            if (!Server.onlineUsers.ContainsKey(_username))
            {
                //Handle Error If It Keeps happening
                Logger.StoreError($"Logout Request Unhandled Exception Occurred, Check ClientHandle");
                return;
            }

            Logger.StoreLog($"{_username} is requesting to be logged out.");
            AuthenticationHandler.RemoveAToken(Server.clients[_fromClient].User.AuthenticationToken);
            ServerSend.SendMessageToClient(_fromClient, Message.LoggedOutSuccessful);
            Server.clients[_fromClient].LogOut();
        }
        public static async Task DeleteProfileRequest(int _fromClient, Packet _packet)
        {
            int _clientIdCheck = _packet.ReadInt();
            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }
            string _password = _packet.ReadString();

            string _username = Server.clients[_fromClient].User.Username;
            User user = await Task.Run(() => MongoCRUD.LoadRecordByUser<User>(Constants.USERS_TABLE, _username));
            if (user == null)
            {
                Logger.StoreError($"Username {_username} doesn't exist for account deletion, it's currently unhandled");
                return;
            }
            if (!PasswordHashing.CheckPassword(user.Password, _password))
            {
                ServerSend.SendMessageToClient(_fromClient, Message.AccountDeletionFailureWrongPassword);
                return;
            }

            //Delete User
            AuthenticationHandler.RemoveAToken(Server.clients[_fromClient].User.AuthenticationToken);
            var result = MongoCRUD.DeleteUser<User>(Constants.USERS_TABLE, _username);

            ServerSend.SendMessageToClient(_fromClient, Message.DeleteAccountSuccessful);
            Server.clients[_fromClient].User.IsMarkedForDeletion = true;
            Server.clients[_fromClient].LogOut();

        }

        public static async Task HandleConnectionCheck(int _fromClient, Packet _packet)
        {
            int _clientIdCheck = _packet.ReadInt();
            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }

            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);
            ServerSend.SendMessageToClient(_fromClient, Message.ClientConnection);
        }
        public static async Task HandlePurchaseRequestWithGold(int _fromClient, Packet _packet)
        {
            int _clientIdCheck = _packet.ReadInt();
            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }
            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);
            var _requestedItemId = _packet.ReadInt();

            string _username = Server.clients[_fromClient].User.Username;
            UserInventoryManager.BuyItemWithGold(_username, _requestedItemId, _fromClient);
        }

        public static async Task HandleDailyRewardClaimRequest(int _fromClient, Packet _packet)
        {
            int _clientIdCheck = _packet.ReadInt();
            if (_fromClient != _clientIdCheck)
            {
                Logger.StoreError($"{_fromClient} and {_clientIdCheck} don't match, Not Reading The Rest of The Packet");
                return;
            }
            OnlineCheck.UpdateClientLastResponseTime(Server.clients[_fromClient]);

            int _dailyReward = _packet.ReadInt();
            string _username = Server.clients[_fromClient].User.Username;
            UserInventoryManager.ClaimDailyTrack(_username, _fromClient, _dailyReward);
        }
    }
}
