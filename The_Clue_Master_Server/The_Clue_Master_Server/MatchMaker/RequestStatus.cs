using System;
using System.Collections.Generic;
using System.Text;

namespace The_Clue_Master_Server
{
    public enum RequestStatus
    {
        fresh,
        processing,
        buildHasStarted,
        joining,
        completed
    }
}
