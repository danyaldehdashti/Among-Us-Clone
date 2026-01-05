    using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;
using Mirror;

namespace Script.Danyal.MiniGames.FindGameObject
{
    public class FindGameObject : MonoBehaviour
    {
        [SerializeField] private GameObject taskComplite;

        [SerializeField] private GameObject miniGame;

        [SerializeField] private GameObject [] things;

        private int _randomNumber;
        private int _choseNumber;

        private void Start()
        {
            _randomNumber = Random.Range(0, 4 + 1);
            Debug.Log(_randomNumber);
            things[_randomNumber].SetActive(true);
        }

        public void InputThing(int index)
        {
            _choseNumber = index;
            Win();
        }


        private void Win()
        {
            if (_randomNumber == _choseNumber)
            {
                taskComplite.SetActive(true);
                NetworkClient.localPlayer.gameObject.GetComponent<TaskHandlerBehaviour>().TaskDone();
                NetworkClient.localPlayer.gameObject.GetComponent<CharacterUIHandler>().taskButton.interactable = false;
                Invoke(nameof(CloseMiniGame), 3f);
            }
        }
        
        public void CloseMiniGame()
        {
            Destroy(miniGame);
        }
    }
}
