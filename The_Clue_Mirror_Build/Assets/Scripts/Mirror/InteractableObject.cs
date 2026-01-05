//using Mirror;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.Experimental.Rendering.Universal;

//public class InteractableObject : NetworkBehaviour , IInteractable
//{
//   public List<GuestBookInfo> guestBookInfos = new List<GuestBookInfo>();
    
 
//    [SerializeField] public InteractableObjectType interactableObjectType;
//    [Header("VoteButton Stuff")]
//    [SyncVar]
//    public float voteButtonTimeRemaining = 100;
//    [Header("Door Stuff")]
//    [SyncVar(hook = nameof(OpenOrCloseHook))]
//    public bool isOpen;

//    [SyncVar]
//    public int cdOpenClose;

//    [SerializeField] private int startingCooldown;
    
//    [Header("Dependencies")]
//    [SerializeField] ShadowCaster2D shadowCaster;
//    [SerializeField] Collider2D myCollider;
//    [SerializeField] Animator animator;

//    private float timer;

    

//    [ServerCallback]
//    void Update()
//    {

//        if (interactableObjectType != InteractableObjectType.door) return;
//        if (cdOpenClose <= 0) return;
//        timer -= Time.deltaTime;
//        if(timer<=0)
//        {
//            cdOpenClose--;
//            timer = 1f;
//        }

//    }
//    [Server]
//    public void OpenOrClose()
//    {
//        if (cdOpenClose != 0) return;
//        isOpen = !isOpen;
//    }
//    [ClientCallback]
//    private void OpenOrCloseHook(bool oldValue, bool newValue)
//    {
//        if (newValue)
//        {
//            shadowCaster.enabled = false;
//            myCollider.enabled = false;
//            //Activate Animation
//        }
//        else
//        {
//            shadowCaster.enabled = true;
//            myCollider.enabled = true;
//            //Activate Animation
//        }
//    }

//    public InteractableObjectType GetObjectType()
//    {
//        return interactableObjectType;
//    }
//}
