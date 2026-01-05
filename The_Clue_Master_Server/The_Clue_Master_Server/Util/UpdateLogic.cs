using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Serilog;
using Serilog.Events;

namespace The_Clue_Master_Server
{
    class UpdateLogic
    {
        static double _searchTimer = Constants.INTERVAL_SEARCH_MATCH;
        static double _validateOnlineUsers = Constants.INTERNAL_VALIDATE_ONLINE_USERS;
        static double _checkForInvalidatedMatchTokens = Constants.INTERVAL_MATCH_TOKEN_INVALIDATION;
        static double _checkForInvalidatedPasswrodReqeusts = Constants.INTERVAL_PASSWORD_REQUESTS_INVALIDATION;

        static bool _checkFriendRequests = false;
        private static bool isInitialized = false;
        private static DateTime lastUpdate;
        public static void Update()
        {
            if (isInitialized == false)
            {
                isInitialized = true;
                lastUpdate = DateTime.Now;
                return;
            }
            double _timeBetweenUpdates = (DateTime.Now - lastUpdate).TotalMilliseconds;

            _searchTimer -= _timeBetweenUpdates;
            _validateOnlineUsers -= _timeBetweenUpdates;
            _checkForInvalidatedMatchTokens -= _timeBetweenUpdates;
            _checkForInvalidatedPasswrodReqeusts -= _timeBetweenUpdates;
            if (_searchTimer <= 0)
            {
                MatchMaker.ProcessSearchesForMatch();
                _searchTimer = Constants.INTERVAL_SEARCH_MATCH;

            }
            if (_validateOnlineUsers <= 0)
            {
                OnlineCheck.PerformTimeCheck();
                _validateOnlineUsers = Constants.INTERNAL_VALIDATE_ONLINE_USERS;

            }
            if(_checkForInvalidatedMatchTokens <= 0)
            {
                Task.Run(()=> MatchMaker.CheckUsersWhoGotMatchToken());
                _checkForInvalidatedMatchTokens = Constants.INTERVAL_MATCH_TOKEN_INVALIDATION;
            }
            if (_checkForInvalidatedPasswrodReqeusts <= 0)
            {
                Server.ValidatePasswordRequests();
                _checkForInvalidatedPasswrodReqeusts = Constants.INTERVAL_PASSWORD_REQUESTS_INVALIDATION;
            }
            var date = DateTime.Now;
            if (date.Hour == 2)
                _checkFriendRequests = true;
            if (date.Hour == 3 && date.Minute >= 29 && date.Minute <= 30 && _checkFriendRequests == true)
            {
                _checkFriendRequests = false;

                ///Complete This If Statement
            }
            lastUpdate = DateTime.Now;
            MatchMaker.ProcessMatchRequests();
            
        }
    }
}
