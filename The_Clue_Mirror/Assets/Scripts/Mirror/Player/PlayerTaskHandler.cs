using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTaskHandler : TaskHandlerBehaviour
{
   
    public override void TaskDone() => CMDTaskDone(CurrentTask);

    public override void FixTheLightDone() => CmdFixTheLightDone(CurrentFixLight);
    public override void DefuseBombDone() => CmdDefuseBombDone(CurrentDefuseBomb);

    [Command]
    public void CMDTaskDone(GameObject task)
    {
        TaskObject interactableObject = task.GetComponent<TaskObject>();

        if (interactableObject.IsCompleted == false)
        {
            interactableObject.IsCompleted = true;
            interactableObject.UpdateTasks();
        }
    }
    [Command]
    public void CmdFixTheLightDone(GameObject fixTheLight)
    {
        var lightFix = fixTheLight.GetComponent<LightFix>();
        if (lightFix.IsCompleted == false)
        {
            lightFix.CompleteFixTheLight();
        }
    }
    [Command]
    public void CmdDefuseBombDone(GameObject defuseBomb)
    {
        var bomb = defuseBomb.GetComponent<Bomb>();
        if (bomb.IsDefused == false)
        {
            bomb.DefuseBomb();
        }
    }
}

