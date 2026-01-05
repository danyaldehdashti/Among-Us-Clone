
using UnityEngine;

public class AIKillHandler : KillHandlerBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private AIHandler myAIHandler;
    private GameManager gameManager;

    public void KillFromAI(PlayerBehaviour playerBehaviour)
    {
        if (gameManager == null) gameManager = FindObjectOfType<GameManager>();
        for (int i = 0; i < gameManager.murdererInfos.Count; i++)
        {
            if (gameManager.murdererInfos[i].murdererID == myAIHandler.InGameID)
            {
                int targetId = playerBehaviour.InGameID;
                if (gameManager.KillPlayer(myAIHandler.InGameID, targetId))
                {
                    float x = playerBehaviour.gameObject.transform.position.x;
                    float y = playerBehaviour.gameObject.transform.position.y;
                    SetPositionToCorpse(x, y);
                    return;
                }
                else
                    continue;
            }
            else
                continue;
        }
    }
    public override void SetPositionToCorpse(float x, float y) => transform.position = new Vector3(x, y);
}
