
/// <summary>
/// This Class Holds The Data for murderers, the cooldown, ID,if they used their ability or not
/// </summary>
public class MurdererInfo
{
    public int murdererID;
    public string murdererName;
    public float killCooldownRemaining;
    /// <summary>
    /// This is for resetting the cooldown for the kill
    /// </summary>
    public bool recentlyKilled = false;
    public bool alive = true;
    public int characterID;
}