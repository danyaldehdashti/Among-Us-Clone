using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace The_Clue_Master_Server
{
    public class UserInventoryManager
    {
        public static List<DailyReward> dailyRewards = new List<DailyReward>();

        public static void InitializeDailyRewards()
        {
            dailyRewards.Add(new DailyReward(10, 0));
            dailyRewards.Add(new DailyReward(20, 0));
            dailyRewards.Add(new DailyReward(40, 0));
            dailyRewards.Add(new DailyReward(80, 0));
            dailyRewards.Add(new DailyReward(0, 10));
            dailyRewards.Add(new DailyReward(150, 0));
            dailyRewards.Add(new DailyReward(200, 0));
            dailyRewards.Add(new DailyReward(250, 0));
            dailyRewards.Add(new DailyReward(300, 0));
            dailyRewards.Add(new DailyReward(0, 20));
            dailyRewards.Add(new DailyReward(350, 0));
            dailyRewards.Add(new DailyReward(400, 0));
            dailyRewards.Add(new DailyReward(450, 0));
            dailyRewards.Add(new DailyReward(500, 30));


        }
        public static async Task<UserExperienceAndInventory> GetInventoryOrGenerateInventory(string _username)
        {
            UserExperienceAndInventory FetchedDataFromDatabase = await Task.Run(() => MongoCRUD.LoadRecordByUser<UserExperienceAndInventory>(Constants.USERS_INVENTORY_TABLE, _username));
            if(FetchedDataFromDatabase == null)
            {
                FetchedDataFromDatabase = new UserExperienceAndInventory(_username);
                await Task.Run(() => MongoCRUD.InsertRecord(Constants.USERS_INVENTORY_TABLE,FetchedDataFromDatabase));
            }
            return FetchedDataFromDatabase;

        }
        
        public static void AddXPToClient(string _userName,int xpAmount)
        {
            if (!Server.onlineUsers.ContainsKey(_userName)) return;
            var _userInventory = Server.onlineUsers[_userName].client.userExperienceAndInventory;
            _userInventory.experience += xpAmount;
            //Implement Logic for Leveling Up
        }
        public static void AddGemToClient(string _userName,int gemAmount)
        {
            if (gemAmount == 0) return;
            if (!Server.onlineUsers.ContainsKey(_userName)) return;
            var _userInventory = Server.onlineUsers[_userName].client.userExperienceAndInventory;
            _userInventory.gem += gemAmount;
        }
        public static void AddGoldToClient(string _userName,int goldAmount)
        {
            if (goldAmount == 0) return;
            if (!Server.onlineUsers.ContainsKey(_userName)) return;
            var _userInventory = Server.onlineUsers[_userName].client.userExperienceAndInventory;
            _userInventory.gold += goldAmount;
        }
        public static void BuyItemWithGold(string _username,int _requestedItemId, int _clientId)
        {
            if (!Server.onlineUsers.ContainsKey(_username)) return;
            var _userInventory = Server.onlineUsers[_username].client.userExperienceAndInventory;
            var _userGold = _userInventory.gold;
            var _requestedItem = ItemsManager.GetItemWithId(_requestedItemId);
            if (_requestedItem == null) return;
            if (_requestedItem.GetPriceWithGold() > _userGold) return;
            if (_userInventory.Inventory.idToItems.ContainsKey(_requestedItemId)) return;
            
            _userInventory.gold -= _requestedItem.GetPriceWithGold();
            _userInventory.Inventory.idToItems.Add(_requestedItemId, _requestedItem.GetItemName());
            Server.onlineUsers[_username].client.userExperienceAndInventory = _userInventory;

            
            ServerSend.PurchaseSuccessfulWithGold(_clientId, _requestedItemId, _userInventory.gold);
            
        }
        public static void ClaimDailyTrack(string _username,int _clientId, int _requestedDailyTrack)
        {
            if (!Server.onlineUsers.ContainsKey(_username)) return;
            var _userInventory = Server.onlineUsers[_username].client.userExperienceAndInventory;
            if (_userInventory.dailyTrack != _requestedDailyTrack) return;
            if (_userInventory.isDailyTrackClaimed) return;
            _userInventory.isDailyTrackClaimed = true;
            var _userDailyTrack = _userInventory.dailyTrack;
            AddGoldToClient(_username, dailyRewards[_userDailyTrack].gold);
            AddGemToClient(_username, dailyRewards[_userDailyTrack].gem);

            Server.onlineUsers[_username].client.userExperienceAndInventory = _userInventory;
            ServerSend.DailyTrackClaimedSuccessfuly(_clientId,_userInventory.dailyTrack);

        }
        public static UserExperienceAndInventory CheckDailyLoginAndIncrementIfPossible(string _username,UserExperienceAndInventory _userInventory)
        {
            var _today = DateTime.Today.DayOfYear;
            var _lastLogin = _userInventory.lastLoginDay;
            //End Of Year Reached
            if((_today == 0 && _lastLogin == 365) || (_today == _lastLogin + 1))
            {
                _userInventory.dailyTrack++;
                _userInventory.isDailyTrackClaimed = false;
            }
            else if(_today - _lastLogin > 1)
            {
                _userInventory.dailyTrack = 0;
                _userInventory.isDailyTrackClaimed = false;
            }
            _userInventory.lastLoginDay = _today;
            //Reset The Daily Reward Track
            if(_userInventory.dailyTrack == Constants.DAILY_REWARD_UPPER_LIMIT)
            {
                _userInventory.dailyTrack = 0;
            }

            return _userInventory;
        }
    }
}
