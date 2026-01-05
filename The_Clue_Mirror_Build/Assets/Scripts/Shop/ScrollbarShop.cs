using UnityEngine;
using UnityEngine.UI;

namespace Script.Danyal.Shop
{
    public class ScrollbarShop : MonoBehaviour
    {
        public Scrollbar scrollbarShop;
        public GameObject activeSkins;
        public GameObject activeFaces;
        public GameObject activeBouldle;
        
        void Update()
        {
            if (scrollbarShop.value>=0.70)
            {
                activeBouldle.SetActive(true);
                activeSkins.SetActive(false);
                activeFaces.SetActive(false);
            }
            if (scrollbarShop.value<=0.70 && scrollbarShop.value>=0.35)
            {
                activeBouldle.SetActive(false);
                activeSkins.SetActive(false);
                activeFaces.SetActive(true);
            }
            if (scrollbarShop.value<=0.35)
            {
                activeBouldle.SetActive(false);
                activeSkins.SetActive(true);
                activeFaces.SetActive(false);
            }
        }
    }
}
