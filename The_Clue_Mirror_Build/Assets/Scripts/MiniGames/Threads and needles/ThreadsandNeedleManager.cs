using UnityEngine;

namespace Script.Danyal.MiniGames.Threads_and_needles
{
    public class ThreadsandNeedleManager : MonoBehaviour
    {
        [HideInInspector] public int holeComplite;

        public void WinSystem()
        {
            if (holeComplite ==6)
            {
                Debug.Log("Win");
            }
        }
    }
}
