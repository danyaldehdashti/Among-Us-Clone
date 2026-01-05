using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class LocalTask
{
    public string locationOfTask;
    public int taskType;
}
public class MissionBoxUI : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private List<TMP_Text> taskTexts;
    /// <summary>
    /// Activate These When The Task Is Done
    /// </summary>
    [SerializeField] private List<GameObject> checkBoxFilled;

    [Header("Fill These In Inspector")]
    [SerializeField] private List<string> tasksNames;

    private List<LocalTask> myTasks = new List<LocalTask>();
    public void RecieveTasksAndShowInUI(LocalTask newTask)
    {
        myTasks.Add(newTask);


        string taskName = string.Empty;
        taskName += tasksNames[newTask.taskType] + " " + "in" + " ";
        taskName += myTasks[myTasks.Count - 1].locationOfTask;
        taskTexts[myTasks.Count - 1].text = taskName;

    }
    public void UpdateTask(LocalTask doneTask)
    {

        for (int i = 0; i < myTasks.Count; i++)
        {

            if (doneTask.taskType == myTasks[i].taskType &&
                doneTask.locationOfTask == myTasks[i].locationOfTask)
                checkBoxFilled[i].SetActive(true);
        }
    }
}
