using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace The_Clue_Master_Server
{
    public class MatchPlayerData
    {
        public string Username { get; set; }
        public string Token { get; set; }
        public bool IsHost { get; set; }
        public bool IsValidated { get; set; } = false;
        public DateTime Iat { get; set; }
    }
    public class Match
    {
        public string matchID;

        public bool privateMatch;

        public MatchPlayerData hostRequesterData = new MatchPlayerData();

        public bool inMatch = false;

        public bool isFull;

        public int buildID;

        public int portNumber;
        /// <summary>
        /// Host Requester Is In The Match and ReadyToJoin Will be set to true
        /// </summary>
        public bool readyToJoin = false;

        public List<MatchPlayerData> players = new List<MatchPlayerData>();

        private HashSet<string> tokens = new HashSet<string>();

        public void AddPlayerToMatch(MatchPlayerData _matchPlayerData) => players.Add(_matchPlayerData);
        public void AddHostRequesterInfo(MatchPlayerData _hostRequesterData)
        {
            hostRequesterData = _hostRequesterData;
            players.Add(hostRequesterData);
        }
        public void RemoveAPlayerFromMatch(string _username)
        {

            string _tokenToBeRemoved = string.Empty;
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].Username == _username)
                {
                    _tokenToBeRemoved = players[i].Token;
                    players.RemoveAt(i);
                    break;
                }
            }
            tokens.Remove(_tokenToBeRemoved);
            if (hostRequesterData.Username == _username)
            {
                hostRequesterData = new MatchPlayerData();
            }
        }
        public bool IsPlayerInMatch(string _username) 
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].Username == _username)
                {
                    return true;
                }
            }
            return false;
        }
        public string GetNewToken()
        {
            string _newToken;
            while (true)
            {
                _newToken = GenerateNewToken();
                if (!tokens.Contains(_newToken))
                    break;
            }
            tokens.Add(_newToken);
            return _newToken;
        }
        private static string GenerateNewToken()
        {
            using (RNGCryptoServiceProvider rngCryptoServiceProvider = new RNGCryptoServiceProvider())
            {
                byte[] randomBytes = new byte[Constants.MATCH_TOKEN_LENGTH];
                rngCryptoServiceProvider.GetBytes(randomBytes);

                // Convert the random bytes to a hexadecimal string
                StringBuilder sb = new StringBuilder();
                foreach (byte b in randomBytes)
                {
                    sb.Append(b.ToString("X2"));
                }

                return sb.ToString();
            }
        }
        public bool IsAbleToJoinThisMatch()
        {
            if(readyToJoin == false)
                return false;
            if (inMatch == true)
                return false;
            if (players.Count >= Constants.MAXIMUM_NUMBER_OF_PLAYERS_IN_MATCH)
                return false;
            return true;
        }
        public List<MatchPlayerData> GetUncheckedAndInvalidatedPlayers()
        {
            List<MatchPlayerData> _questionablePlayers = new List<MatchPlayerData>();
            if(hostRequesterData != null)
            {
                if (hostRequesterData.IsValidated == false
                    && (DateTime.Now - hostRequesterData.Iat).TotalMinutes >= Constants.MINUTES_ALLOWED_FOR_MATCH_AUTHENTICATION)
                    _questionablePlayers.Add(hostRequesterData);
            }
            for (int i = 0; i < players.Count; i++)
            {
                if (_questionablePlayers.Contains(players[i]))
                    continue;
                if (players[i].IsValidated == false
                    && (DateTime.Now - hostRequesterData.Iat).TotalMilliseconds >= Constants.MINUTES_ALLOWED_FOR_MATCH_AUTHENTICATION)
                {
                    _questionablePlayers.Add(players[i]);
                }
            }
            return _questionablePlayers;
        }
        public void ValidatePlayer(string _username)
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].Username == _username)
                {
                    players[i].IsValidated = true;
                    return;
                }
            }
        }
        public void ValidateHostRequester()
        {
            hostRequesterData.IsValidated = true;
        }
    }
}
