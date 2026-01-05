using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace The_Clue_Master_Server
{
    public class InventorySerializer
    {
        [Obsolete]
        public static async Task SerializeInventoryAndSendData(int _fromClient, UserExperienceAndInventory _userExperienceAndInventory)
        {
            //using Packet _packet = new Packet((int)ServerToClientPackets.InitialInventory);

            //_packet.Write(_userExperienceAndInventory.experience);
            //_packet.Write(_userExperienceAndInventory.level);
            //_packet.Write(_userExperienceAndInventory.gem);
            //_packet.Write(_userExperienceAndInventory.gold);
            //_packet.Write(_userExperienceAndInventory.dailyTrack);
            //_packet.Write(_userExperienceAndInventory.isDailyTrackClaimed);

            ////Serialize Dictionary
            //_packet.Write(_userExperienceAndInventory.Inventory.idToItems.Count);
            //foreach (var item in _userExperienceAndInventory.Inventory.idToItems)
            //{
            //    _packet.Write(item.Key);
            //    _packet.Write(item.Value);
            //}

            //ServerSend.SendTCPDataToClient(_fromClient, _packet);
        }
    }
}
