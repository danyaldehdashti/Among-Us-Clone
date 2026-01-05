using System.Collections.Generic;

public class DetectiveInfo
{
    public int detectiveID;
    public string detectiveName;
    public List<TaskObject> tasks = new List<TaskObject>();
    public bool alive = true;
    public int characterID;
}