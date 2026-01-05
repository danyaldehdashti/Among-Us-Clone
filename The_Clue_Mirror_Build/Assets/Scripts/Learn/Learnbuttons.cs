using UnityEngine;

namespace Script.Danyal
{
    public class Learnbuttons : MonoBehaviour
    {
        public GameObject [] seenShow;
        public GameObject[] tutorials;
        public int intMangaer;

        private void Start()
        {
            intMangaer = 1;
        }

        void Update()
        {
            if (intMangaer==1)
            {


                seenShow[0].SetActive(true);
                seenShow[1].SetActive(false);
                tutorials[0].SetActive(true);
                tutorials[1].SetActive(false);
            }
            if (intMangaer==2)
            {
                seenShow[0].SetActive(false);
                seenShow[1].SetActive(true);
                tutorials[0].SetActive(false);
                tutorials[1].SetActive(true);
            }
            if (intMangaer==3)
            {
                seenShow[1].SetActive(false);
                seenShow[2].SetActive(true);
                seenShow[3].SetActive(false);
            }
            if (intMangaer==4)
            {
                seenShow[2].SetActive(false);
                seenShow[3].SetActive(true); 
                seenShow[4].SetActive(false);
            }
            if (intMangaer==5)
            {
                seenShow[3].SetActive(false);
                seenShow[4].SetActive(true);
                seenShow[5].SetActive(false);
            }
            if (intMangaer==6)
            {
                seenShow[4].SetActive(false);
                seenShow[5].SetActive(true);
            }
        }
        public void Up_Seen()
        {
            if (intMangaer<2)
            {
                intMangaer += 1;
            }
        }
        public void Down_Seen()
        {
            if (intMangaer> 1)
            {
                intMangaer -= 1;
            }
        }
    
    }
}
