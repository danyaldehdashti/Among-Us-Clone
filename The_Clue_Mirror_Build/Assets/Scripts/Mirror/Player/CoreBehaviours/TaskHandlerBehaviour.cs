using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TaskHandlerBehaviour : NetworkBehaviour
{
    [SyncVar]
    private int tasksRemainingForMyself = -1;

    public int TasksRemainingForMyself 
    { 
        get => tasksRemainingForMyself;
        [Server]
        set => tasksRemainingForMyself = value; 
    }
 

    [SyncVar]
    private int allTasksDone = 0;

    public int AllTasksDone
    {
        get => allTasksDone;
        [Server]
        set => allTasksDone = value;
    }


    [SyncVar]
    private int allTasksCount = 0;
    public int AllTasksCount 
    { 
        get => allTasksCount; 
        [Server]
        set => allTasksCount = value;
    }
    public GameObject CurrentTask { get; set; }
    public GameObject CurrentFixLight { get; set; }
    public GameObject CurrentDefuseBomb { get; set; }
    public List<GuestBookInfo> RetrievedGuestBookInfos { get; set; } = new List<GuestBookInfo>();

    public virtual void TaskDone() { }

    public virtual void FixTheLightDone() {}
    public virtual void DefuseBombDone() {}


}
