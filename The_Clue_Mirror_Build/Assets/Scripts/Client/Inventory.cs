using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class Inventory
{
    /// <summary>
    /// These Events Will Be Called When Something Happens
    /// </summary>
    public event Action<int> OnChangeLevel;
    public event Action<int> OnChangeExperience;
    public event Action<int> OnChangeGold;
    public event Action<int> OnChangeGem;
    private int _level;
    private int _experience;
    private int _gold;
    private int _gem;
    private int _dailyTrack;
    private bool _isDailyTrackClaimed;
    private Dictionary<int, string> tokenToItems;

    public List<DailyReward> DailyRewards { get; set; } = new List<DailyReward>();
    public int Level
    {
        get => _level; 
        set
        {
            _level = value;
            OnChangeLevel?.Invoke(_level);
        }
    }
    public int Experience
    {
        get => _experience; set
        {
            _experience = value;
            OnChangeExperience?.Invoke(_experience);
        }
    }
    public int Gold
    {
        get => _gold; set
        {
            _gold = value;
            OnChangeGold?.Invoke(_gold);
        }
    }
    public int Gem
    {
        get => _gem; set
        {
            _gem = value;
            OnChangeGem?.Invoke(_gem);
        }
    }

    public int DailyTrack { get => _dailyTrack; set => _dailyTrack = value; }
    public Dictionary<int, string> TokenToItems { get => tokenToItems; set => tokenToItems = value; }
    public bool IsDailyTrackClaimed { get => _isDailyTrackClaimed; set => _isDailyTrackClaimed = value; }

    public void InitializeDailyRewards()
    {
        DailyRewards.Add(new DailyReward(10, 0));
        DailyRewards.Add(new DailyReward(20, 0));
        DailyRewards.Add(new DailyReward(40, 0));
        DailyRewards.Add(new DailyReward(80, 0));
        DailyRewards.Add(new DailyReward(0, 10));
        DailyRewards.Add(new DailyReward(150, 0));
        DailyRewards.Add(new DailyReward(200, 0));
        DailyRewards.Add(new DailyReward(250, 0));
        DailyRewards.Add(new DailyReward(300, 0));
        DailyRewards.Add(new DailyReward(0, 20));
        DailyRewards.Add(new DailyReward(350, 0));
        DailyRewards.Add(new DailyReward(400, 0));
        DailyRewards.Add(new DailyReward(450, 0));
        DailyRewards.Add(new DailyReward(500, 30));
    }
}

public class DailyReward
{
    public int gold = 0;
    public int gem = 0;

    public DailyReward(int gold, int gem)
    {
        this.gold = gold;
        this.gem = gem;
    }


}