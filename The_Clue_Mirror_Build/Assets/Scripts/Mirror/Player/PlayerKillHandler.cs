using Mirror;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerKillHandler : KillHandlerBehaviour
{

    [Header("Dependencies")]
    [SerializeField] private PlayerBehaviour myPlayerHandler;
    [SerializeField] private RoleHandlerBehaviour myRoleHandler;
    [SerializeField] private CharacterUIHandler myCharacterUIHandler;

    

    private GameManager gameManager;
    public override void KillCooldownRemainingHook(float oldValue, float newValue)
    {
        if (!isLocalPlayer) return;
        if (newValue > 0)
        {
            myCharacterUIHandler.killButton.GetComponentInChildren<TMP_Text>().text = ((int)newValue).ToString();
        }

        else if (newValue <= 0)
        {
            myCharacterUIHandler.killButton.GetComponentInChildren<TMP_Text>().text = string.Empty;
            if (targets.Count > 0)
            {
                myCharacterUIHandler.ActivateKillButton();

            }
        }
    }
    public override void Kill()
    {
        if (myRoleHandler.IsMurderer && KillCooldownRemaining == 0 && targets.Count >= 1)
        {
            CMDKill(myPlayerHandler.InGameID, targets);
        }
    }
    [Command]
    public void CMDKill(int inGameID, List<PlayerBehaviour> targetHanlders)
    {
        if (!myRoleHandler.IsMurderer) return;
        if (gameManager == null) gameManager = FindObjectOfType<GameManager>();

        for (int i = 0; i < gameManager.murdererInfos.Count; i++)
        {
            if (gameManager.murdererInfos[i].murdererID == inGameID)
            {

                foreach (PlayerBehaviour playerHandler in targetHanlders)
                {

                    int targetId = playerHandler.InGameID;
                    if (gameManager.KillPlayer(inGameID, targetId))
                    {
                        float x = playerHandler.gameObject.transform.position.x;
                        float y = playerHandler.gameObject.transform.position.y;
                        SetPositionToCorpse(x, y);
                        return;
                    }
                    else
                        continue;
                }
            }
            else
                continue;
        }
    }
    public override void SetPositionToCorpse(float x, float y) => TargetSetPositionToCorpse(x, y);
    /// <summary>
    /// This Will be called to set the position to corpse, after a murderer killed someone
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    [TargetRpc]
    public void TargetSetPositionToCorpse(float x, float y)
    {
        transform.SetPositionAndRotation(new Vector3(x, y), Quaternion.identity);
    }
}