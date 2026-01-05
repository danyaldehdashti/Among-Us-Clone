using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBombPlanter : BombPlanterBehaviour
{
    [Command]
    public void CmdPlantBomb()
    {
        if (bombManager == null) bombManager = FindObjectOfType<BombManager>();
        if (!myRoleHandler.IsMurderer) return;
        bombManager.AddBomb(transform.position);
    }
    public override void PlantBomb() => CmdPlantBomb();

}
