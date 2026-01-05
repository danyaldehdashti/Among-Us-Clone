using UnityEngine;
using UnityEngine.UI;

namespace Script.Danyal.MiniGames.Puzzle
{
    public class RandomPuzzle : MonoBehaviour
    {
        public SpriteRenderer [] myslise;

        public Sprite[] wolf;
        public Sprite[] beare;
        public Sprite[] panda;
        public Sprite[] frag;

        private int _randomPuzzle;
        private void Start()
        {
            _randomPuzzle  = Random.Range(0, 4);
            SetTheSprits();
        }

        private void SetTheSprits()
        {
            switch (_randomPuzzle)
            {
                case 1:
                    for (int i = 0; i < 9; i++)
                    {
                        myslise[i].sprite = wolf[i];
                    }
                    break;

                case 2:
                    for (int i = 0; i < 9; i++)
                    {
                        myslise[i].sprite = beare[i];
                    }
                    break;

                case 3:
                    for (int i = 0; i < 9; i++)
                    {
                        myslise[i].sprite = panda[i];
                    }
                    break;

                case 4:
                    for (int i = 0; i < 9; i++)
                    {
                        myslise[i].sprite = frag[i];
                    }
                    break;
            }
        }
    }
}
