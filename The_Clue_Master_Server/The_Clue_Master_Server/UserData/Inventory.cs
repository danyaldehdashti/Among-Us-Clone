using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace The_Clue_Master_Server
{
    public class UserExperienceAndInventory
    {
        [BsonId]
        public Guid Id { get; set; }

        public string Username;
        public int experience;
        public int level;
        public int gold;
        public int gem;
        public Inventory Inventory;
        public int dailyTrack;
        public bool isDailyTrackClaimed;
        public int lastLoginDay;
        public UserExperienceAndInventory(string _username)
        {
            Username = _username;
            experience = 1;
            level = 1;
            gold = 0;
            gem = 0;
            dailyTrack = 0;
            isDailyTrackClaimed = false;
            lastLoginDay = DateTime.Now.DayOfYear;
            Inventory = new Inventory();
        }
    }

    public class Inventory
    {
        public Dictionary<int, string> idToItems;
        public Inventory() => idToItems = new Dictionary<int, string>();
    }
}
