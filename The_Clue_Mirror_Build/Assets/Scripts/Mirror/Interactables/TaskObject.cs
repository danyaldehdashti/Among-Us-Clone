using Mirror;
using System.Collections;
using System.Collections.Generic;
using The_Clue;
using UnityEngine;

public class TaskObject : NetworkBehaviour , IInteractable ,  IAIFinishTask
{
    [SyncVar(hook = nameof(TaskHook))]
    private Task task = null;
    public Task Task
    {
        get => task;
        [Server]
        set => task = value;
    }
    [SyncVar(hook = nameof(IsCompletedHook))]
    private bool isCompleted = false;
    public bool IsCompleted
    {
        get => isCompleted;
        [Server]
        set => isCompleted = value;
    }

    public static List<TaskObject> allTaskObjects = new List<TaskObject>();

    [Header("Dependency")]
    [SerializeField] private List<GameObject> miniGameObjectPrefabs;
    [HideInInspector] private MiniIconInMap myMiniGame;

    [Header("Fill This With Persian Text")]
    [SerializeField] public string locationOfTask;
    public void TaskHook(Task oldValue, Task newValue)
    {
        var localPlayerHandler = NetworkClient.localPlayer.GetComponent<PlayerBehaviour>();
        
        if (newValue.detectiveID != localPlayerHandler.InGameID)
        {
            return;
        }
        var newLocalTask = new LocalTask();
        newLocalTask.taskType = newValue.taskType;
        newLocalTask.locationOfTask = locationOfTask;
        var localCharacterUIHandler = localPlayerHandler.gameObject.GetComponent<CharacterUIHandler>();
        localCharacterUIHandler.PassTaskToMissionBox(newLocalTask);
        if (!localPlayerHandler.isLocalPlayer)
            return;
        myMiniGame = Instantiate(miniGameObjectPrefabs[newValue.taskType]).GetComponent<MiniIconInMap>();
        myMiniGame.transform.position = transform.position;
    }
    public void UpdateTasks()
    {
        GameManager gameManager = FindObjectOfType<GameManager>();

        gameManager.UpdateTasks(Task.detectiveID);
    }

    public void IsCompletedHook(bool oldValue, bool newValue)
    {
        var localPlayerHandler = NetworkClient.localPlayer.GetComponent<PlayerBehaviour>();
        if (newValue != true) return;
        if (Task.detectiveID != localPlayerHandler.InGameID)
        {
            return;
        }
        var newLocalTask = new LocalTask
        {
            locationOfTask = locationOfTask,
            taskType = Task.taskType
        };
        var localCharacterUIHandler = localPlayerHandler.gameObject.GetComponent<CharacterUIHandler>();
        localCharacterUIHandler.PassDoneTaskToMissionBox(newLocalTask);
        if (!localPlayerHandler.isLocalPlayer)
            return;
        myMiniGame.DeactivateMiniGame();

    }
    private void Awake()
    {
        allTaskObjects.Add(this);
    }
    private void OnDestroy()
    {
        allTaskObjects.Remove(this);
    }

    public void ActivateCorrespondingUIButton(CharacterUIHandler characterUIHandler, PlayerBehaviour playerHandler)
    {
        if (characterUIHandler.taskButton == null)
        {
            return;
        }
        if (Task == null)
        {
            return;
        }
        if (Task.detectiveID == playerHandler.InGameID && !IsCompleted)
        {
            characterUIHandler.taskButton.interactable = true;

            myMiniGame.ActivateHighlight();

            playerHandler.gameObject.GetComponent<TaskHandlerBehaviour>().CurrentTask = gameObject;

            characterUIHandler.currentTaskType = Task.taskType;
        }
    }
    public void DeactivateCorrespondingUIButton(CharacterUIHandler characterUIHandler, PlayerBehaviour playerHandler)
    {
        if (characterUIHandler.taskButton == null)
        {
            return;
        }
        if (Task == null)
        {
            return;
        }

        if (Task.detectiveID == playerHandler.InGameID)
        {
            characterUIHandler.taskButton.interactable = false;
            myMiniGame.DeactivateHighlight();
        }
    }

    public void DoTask()
    {
        if (isCompleted) return;
        isCompleted = true;
        UpdateTasks();
    }

    public void ActOnTask() => DoTask();

}
