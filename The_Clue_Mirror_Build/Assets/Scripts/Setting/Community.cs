using UnityEngine;

namespace Script.Danyal.Setting
{
   public class Community : MonoBehaviour
   {
      public string instagram;
      public string dicord;




      public void Uploade(string index)
      {
         if (index=="instagram")
         {
            Application.OpenURL(instagram);
         }
         if (index=="discord")
         {
            Application.OpenURL(dicord);
         }
      }
   }
}
