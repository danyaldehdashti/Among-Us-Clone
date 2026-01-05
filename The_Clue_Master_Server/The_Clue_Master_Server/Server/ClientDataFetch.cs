using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace The_Clue_Master_Server
{
    public class ClientDataFetch
    {
        public static async Task ValidateAndFetchData(int _buildId, int _cliendIdInGame, string _token)
        {
            //Tell Build To Disconnect him
            if (!Server.onlineUsersWithToken.ContainsKey(_token)) ServerSend.SendClientDataToBuild(_buildId, -_cliendIdInGame,false, null);
            var userData = Server.onlineUsersWithToken[_token];
            ServerSend.SendClientDataToBuild(_buildId, _cliendIdInGame, true, userData);

        }

    }
}
