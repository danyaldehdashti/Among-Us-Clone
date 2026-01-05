using System;
using UnityEngine;

namespace Script.Danyal.MiniGames.Threads_and_needles
{
    public class Sew : MonoBehaviour
    {
        [SerializeField] private GameObject hole;
        [SerializeField] private GameObject yarn;

        public ThreadsandNeedleManager threadsandNeedleManager;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Needle"))
            {
                hole.SetActive(true);
                yarn.SetActive(true);
                threadsandNeedleManager.holeComplite++;
                threadsandNeedleManager.WinSystem();
            }
        }
    }
}
