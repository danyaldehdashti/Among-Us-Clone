using System;
using System.Collections.Generic;
using System.Text;

namespace The_Clue_Master_Server
{
    public class MatchRequest
    {
        public string username;
        public bool privateMatch;



        public RequestStatus requestStatus;

        public MatchRequest(string _username, bool _privateMatch)
        {
            username = _username;
            privateMatch = _privateMatch;
        }
    }
}
