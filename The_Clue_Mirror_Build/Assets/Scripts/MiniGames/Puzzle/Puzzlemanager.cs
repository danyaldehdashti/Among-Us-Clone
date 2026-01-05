using UnityEngine;
using UnityEngine.SceneManagement;
using Mirror;

namespace Script.Danyal.MiniGames.Puzzle
{
    public class PuzzleManager : MonoBehaviour
    {
        public int puzzleNumber;

        [SerializeField] private GameObject taskComplite;

        [SerializeField] private GameObject miniGame;
        public void WinChecker()
        {
            if (puzzleNumber == 9)
            {
                taskComplite.SetActive(true);
                NetworkClient.localPlayer.gameObject.GetComponent<TaskHandlerBehaviour>().TaskDone();
                NetworkClient.localPlayer.gameObject.GetComponent<CharacterUIHandler>().taskButton.interactable = false;
                Invoke(nameof(CloseMiniGame), 3f);
            }
        }

        public void FinishPieces()
        {
            puzzleNumber++;
            
            WinChecker();
        }

        public void CloseMiniGame()
        {
            Destroy(miniGame);
            NetworkClient.localPlayer.gameObject.GetComponent<CharacterUIHandler>().ActivateCanvas();
        }
    }
}
