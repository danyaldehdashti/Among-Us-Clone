using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombPlanterBehaviour : NetworkBehaviour
{
    [Header("Dependency")]
    [SerializeField] protected RoleHandlerBehaviour myRoleHandler;

    protected BombManager bombManager = null;

    public virtual void PlantBomb() { }
}
