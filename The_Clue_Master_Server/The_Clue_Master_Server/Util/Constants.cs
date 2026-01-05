using System;
using System.Collections.Generic;
using System.Text;

namespace The_Clue_Master_Server
{
    class Constants
    {
        public const string APP_NAME = "The Clue English 1.0 Server";

        public const int TICKS_PER_SEC = 40;
        public const int MS_PER_TICK = 1000 / TICKS_PER_SEC;
        /// <summary>
        /// Internal Search Match, This Is for when a client requests to find a match
        /// this is set to 5 seonds, Every 5 seconds reqeusts for search matches will be processed
        /// </summary>
        public const float INTERVAL_SEARCH_MATCH = 5000;

        /// <summary>
        /// Internal Validation of Online Users, Periodically Check If Every User is validated, and their login is not corrupted
        /// </summary>
        public const float INTERNAL_VALIDATE_ONLINE_USERS = 10000;


        public const string DATABASE_NAME = "The_Clue_Server";
        public const string AUTHENTICATION_TOKENS_Table = "Authentication_Tokens";
        public const int AUTHENTICATION_TOKEN_LENGTH = 16;
        public const int MATCH_TOKEN_LENGTH = 10;
        public const string USERS_TABLE = "Users";
        public const string USERS_INVENTORY_TABLE = "Currencies_Inventory";



        public const int DAILY_REWARD_UPPER_LIMIT = 15;

        public const int MAXIMUM_NUMBER_OF_PLAYERS_IN_MATCH = 10;
        public const int MINUTES_ALLOWED_FOR_MATCH_AUTHENTICATION = 1;
        public const float INTERVAL_MATCH_TOKEN_INVALIDATION = 60000;

        public const float INTERVAL_PASSWORD_REQUESTS_INVALIDATION = 60000;

        public const int PORTNUMBER_FOR_CLIENTS = 26950;
        public const int PORTNUMBER_FOR_BUILDS = 26951;
        public const int PORTNUMBER_STARTING_RANGE = 28000;
        public const int PORTNUMBER_ENDING_RANGE = 29000;

        #region Deprecated
        public const string HATS_JSON_PATH = "C:\\The_Clue_0.13_Items\\Hats.json";
        public const string SETS_JSON_PATH = "C:\\The_Clue_0.13_Items\\Sets.json";
        public const string GEM_BUNDLES_JSON_PATH = "C:\\The_Clue_0.13_Items\\Gems.json";

        #endregion


        public const string SSL_CERTIFICATE_PATH = "/home/jinx/certs/The_Clue_English.pfx";
        public const string SSL_CERTIFICATE_PASSWORD = "2nMASlks7o";
        public const string HEADLESS_BUILD_PATH = "/home/jinx/builds/The_Clue_Build_Linux/The_Clue_Build.x86_64";

    }
}
