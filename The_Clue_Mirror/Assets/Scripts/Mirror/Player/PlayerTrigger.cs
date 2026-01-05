using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTrigger : TriggerBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerBehaviour myPlayerHandler;
    [SerializeField] private CharacterUIHandler myCharacterUIHandler;
    [SerializeField] private KillHandlerBehaviour myKillHandler;
    public override void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isLocalPlayer)
            return;
        var interactable = collision.GetComponent<IInteractable>();
        if (interactable != null)
        {
            interactable.ActivateCorrespondingUIButton(myCharacterUIHandler, myPlayerHandler);


        }
        if (!myRoleHandler.IsMurderer)
            return;
        if (collision.CompareTag("Player"))
        {
            PlayerBehaviour tempTarget = collision.GetComponentInParent<PlayerBehaviour>();
            var targetRole = collision.GetComponentInParent<RoleHandlerBehaviour>();
            if (targetRole.IsMurderer) return;
            if (myKillHandler.targets.Contains(tempTarget)) return;

            else
            {
                myKillHandler.targets.Add(tempTarget);

                if (myKillHandler.targets.Count >= 1)
                {
                    myCharacterUIHandler.ActivateKillButton();
                }
            }

        }
    }
    public override void OnTriggerExit2D(Collider2D collision)
    {
        if (!isLocalPlayer)
            return;
        var interactable = collision.GetComponent<IInteractable>();
        if (interactable != null)
        {
            interactable.DeactivateCorrespondingUIButton(myCharacterUIHandler, myPlayerHandler);
        }

        if (!myRoleHandler.IsMurderer)
            return;
        if (collision.CompareTag("Player"))
        {
            PlayerBehaviour tempTarget = collision.GetComponentInParent<PlayerBehaviour>();
            if (myKillHandler.targets.Contains(tempTarget))
            {
                myKillHandler.targets.Remove(tempTarget);

                if (myKillHandler.targets.Count == 0)
                {
                    myCharacterUIHandler.DeActivateKillButton();
                }
            }

        }

    }
}