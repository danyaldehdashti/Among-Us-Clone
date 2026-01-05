using UnityEngine;

namespace Script.Danyal.MiniGames.Threads_and_needles
{
    public class MovementNeedle : MonoBehaviour
    {
        [HideInInspector] public float speed = 10f;
        private Rigidbody2D _needle;
        private Vector3 _touchPosition;
        private Vector3 _direction;
        // Use this for initialization
        private void Start()
        {
            _needle = GetComponent<Rigidbody2D>();
        }

        // Update is called once per frame
        private void Update()
        {
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                _touchPosition = Camera.main.ScreenToWorldPoint(touch.position);
                _touchPosition.z = 0;
                _direction = (_touchPosition - transform.position);
                _needle.velocity = new Vector2(_direction.x, _direction.y) * speed;

                if (touch.phase == TouchPhase.Ended)
                    _needle.velocity = Vector2.zero;
            }
        }
    }
}

