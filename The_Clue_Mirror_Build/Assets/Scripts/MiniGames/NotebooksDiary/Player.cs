using UnityEngine;
using UnityEngine.UI;

namespace Script.Danyal.MiniGames.NotebooksDiary
{
    public class Player : MonoBehaviour
    {
        [SerializeField] private Text toShow;

        [HideInInspector] public Vector2 stratpos;
        [HideInInspector] public Vector2 currentpos;
        [HideInInspector] public Vector2 endpos;

        [HideInInspector] public bool stopTouch;

        [SerializeField] private float swiprange;
        [SerializeField] private float toprange;
      
        void Update()
        {
            Swipe();
        }

        private void Swipe()
        {
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            {
                stratpos = Input.GetTouch(0).position;
            }
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Moved)
            {
                currentpos = Input.GetTouch(0).position;
                Vector2 distance = currentpos - stratpos;
                if (!stopTouch)
                {
                    if (distance.x < -swiprange)
                    {
                        toShow.text = "Left";
                        stopTouch = true;
                    }
                    else if (distance.x > swiprange)
                    {
                        toShow.text = "Right";
                        stopTouch = true;
                    }
                    else if (distance.y > swiprange)
                    {
                        toShow.text = "Up";
                        stopTouch = true;
                    }
                    else if (distance.y < -swiprange)
                    {
                        toShow.text = "Down";
                        stopTouch = true;
                    }
                }
            }

            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended)
            {
                stopTouch = false;

                endpos = Input.GetTouch(0).position;

                Vector2 distance = endpos - stratpos;

                if (Mathf.Abs(distance.x) < toprange && Mathf.Abs(distance.y) < toprange)
                {
                    toShow.text = "Top";
                }
            }
        }
    }
}
