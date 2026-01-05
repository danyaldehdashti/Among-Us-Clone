using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace The_Clue
{
    public class TaskManager : NetworkBehaviour
    {
        [Header("Dependency")]
        [SerializeField] GameManager gameManager;

        private List<TaskObject> miniGames = new List<TaskObject>();
        [Header("Game Settings")]
        [SerializeField] private int howManyTasksForEachPlayer = 4;
        [SerializeField] private int totalTypeOfTasks = 3;

        public int tasksDoneCount = 0;

        public int allTasksCount = 0;

        #region InitializeTasks
        public void InitializeTasks()
        {
            GetMiniGames();

            int tasksCounter = GiveTasksToDetectives();

            allTasksCount = tasksCounter;

            GiveTasksCounterToEachPlayer(tasksCounter);
        }


        private void GetMiniGames()
        {
            for (int i = 0; i < TaskObject.allTaskObjects.Count; i++)
            {
                miniGames.Add(TaskObject.allTaskObjects[i]);
            }
        }
        private int GiveTasksToDetectives()
        {
            List<TaskObject> tempMiniGames = miniGames;

            int tasksCounter = 0;

            for (int i = 0; i < gameManager.detectiveInfos.Count; i++)
            {
                //This For is assigning 4 tasks to each player, yet it breaks if I have more (doesn't apply the last one) or if I have less
                for (int j = 0; j < howManyTasksForEachPlayer; j++)
                {
                    int randomMiniGame = Random.Range(0, tempMiniGames.Count);
                    int typeOfMiniGame = j;
                    //Select one of the tasks at random so we only have one duplicate task
                    if(j>= totalTypeOfTasks)
                    {
                        typeOfMiniGame = Random.Range(0, totalTypeOfTasks);
                    }
                    gameManager.detectiveInfos[i].tasks.Add(tempMiniGames[randomMiniGame]);
                    var task = new Task
                    {
                        taskType = typeOfMiniGame,
                        detectiveID = gameManager.detectiveInfos[i].detectiveID
                    };

                    tempMiniGames[randomMiniGame].Task = task;
                    tempMiniGames.RemoveAt(randomMiniGame);
                    tasksCounter++;
                }

                var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[gameManager.detectiveInfos[i].detectiveID];
                var taskHandler = playerObject.GetComponent<TaskHandlerBehaviour>();
                //magic Number Warning
                taskHandler.TasksRemainingForMyself = howManyTasksForEachPlayer;

            }

            return tasksCounter;
        }
        private void GiveTasksCounterToEachPlayer(int tasksCounter)
        {
            for (int i = 0; i < gameManager.detectiveInfos.Count; i++)
            {
                var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[gameManager.detectiveInfos[i].detectiveID];
                var taskHandler = playerObject.GetComponent<TaskHandlerBehaviour>();

                taskHandler.AllTasksCount = tasksCounter;

            }

            for (int i = 0; i < gameManager.murdererInfos.Count; i++)
            {
                var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[gameManager.murdererInfos[i].murdererID];
                var taskHandler = playerObject.GetComponent<TaskHandlerBehaviour>();

                taskHandler.AllTasksCount = tasksCounter;

            }
        }
        #endregion
        #region UpdateDoneTasks
        public void UpdateDoneTasks(int detectiveID)
        {
            tasksDoneCount++;

            DecreaseTasksForTheSpecificDetective(detectiveID);

            IncreaseDoneTasksForAllPlayers();
        }
        private void DecreaseTasksForTheSpecificDetective(int detectiveID)
        {
            var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[detectiveID];
            var taskHandler = playerObject.GetComponent<TaskHandlerBehaviour>();

            taskHandler.TasksRemainingForMyself--;
        }
        public void IncreaseDoneTasksForAllPlayers()
        {
            for (int i = 0; i < gameManager.detectiveInfos.Count; i++)
            {
                var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[gameManager.detectiveInfos[i].detectiveID];
                var taskHandler = playerObject.GetComponent<TaskHandlerBehaviour>();

                taskHandler.AllTasksDone = tasksDoneCount;
            }

            for (int i = 0; i < gameManager.murdererInfos.Count; i++)
            {
                var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[gameManager.murdererInfos[i].murdererID];
                var taskHandler = playerObject.GetComponent<TaskHandlerBehaviour>();

                taskHandler.AllTasksDone = tasksDoneCount;
            }
        }
        #endregion

    }
}