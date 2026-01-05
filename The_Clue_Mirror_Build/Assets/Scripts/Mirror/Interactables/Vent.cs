using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(NetworkAnimator))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CircleCollider2D))]
public class Vent : NetworkBehaviour , IInteractable
{
    public static List<Vent> allVents = new List<Vent>();

    [Header("Dependency")]
    [SerializeField] public List<GameObject> linkedVents = new List<GameObject>();
    [SerializeField] public Animator animator;   

    public void Awake()
    {
        allVents.Add(this);
    }
    private void OnDestroy()
    {
        allVents.Remove(this);
    }

    public void ActivateCorrespondingUIButton(CharacterUIHandler characterUIHandler, PlayerBehaviour playerHandler)
    {
        var roleHandler = playerHandler.gameObject.GetComponent<RoleHandlerBehaviour>();
        if (!roleHandler.IsMurderer && !roleHandler.IsVenter) return;
        if (playerHandler.gameObject.GetComponent<DeathBehaviour>().IsDead) return;
        var ventHandler = playerHandler.gameObject.GetComponent<VentHandlerBehaviour>();
        if (ventHandler.IsVenting) return;
        ventHandler.CurrentVent = gameObject;
        characterUIHandler.ActivateVentInButton();
    }


    public void DeactivateCorrespondingUIButton(CharacterUIHandler characterUIHandler, PlayerBehaviour playerHandler)
    {
        var roleHandler = playerHandler.gameObject.GetComponent<RoleHandlerBehaviour>();
        if (!roleHandler.IsMurderer && !roleHandler.IsVenter) return;
        if (playerHandler.gameObject.GetComponent<DeathBehaviour>().IsDead) return;
        var ventHandler = playerHandler.gameObject.GetComponent<VentHandlerBehaviour>();
        if (ventHandler.IsVenting) return;
        ventHandler.CurrentVent = null;
        characterUIHandler.DeactivateVentInButton();
        
    }
}
