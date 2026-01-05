using Mirror;
using UnityEngine;

public class PlayerLightSabotageHandler : LightSabotageHandlerBehaviour
{
    [Header("Dependency")]
    [SerializeField] private RoleHandlerBehaviour myRoleHandler;
    [SerializeField] private LightAndCamera myLightAndCamera;
    public override void SabotageLights() => CmdSabotageLights();
    [Command]
    public void CmdSabotageLights()
    {
        if (myRoleHandler.IsMurderer) FindObjectOfType<LightSabotageManager>().SabotageLights();
    }
    public override void FixLights() => TargetFixLights();
    [TargetRpc]
    public void TargetFixLights() => myLightAndCamera.LightFixed();
    public override void SabotageMyLights() => TargetSabotageLights();
    [TargetRpc]
    public void TargetSabotageLights() => myLightAndCamera.LightSabotaged();
}



