using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
public class TriggerBehaviour : NetworkBehaviour
{
    [Header("Base Dependencies")]
    [SerializeField] protected RoleHandlerBehaviour myRoleHandler;

    public virtual void OnTriggerEnter2D(Collider2D collision) { }

    public virtual void OnTriggerExit2D(Collider2D collision) { }
    
}
