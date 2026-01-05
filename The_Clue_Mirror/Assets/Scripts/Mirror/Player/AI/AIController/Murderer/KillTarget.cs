using static UnityEngine.GraphicsBuffer;
using UnityEngine;

namespace AI.Murderer
{
    public class KillTarget : IState
    {
        private MurdererController _murdererController;
        private AIKillHandler _aIKillHandler;

        public KillTarget(MurdererController murdererController, AIKillHandler aIKillHandler)
        {
            _murdererController = murdererController;
            _aIKillHandler = aIKillHandler;
        }

        public void OnEnter()
        {
            _aIKillHandler.KillFromAI(_murdererController.KillTarget.GetComponent<PlayerBehaviour>());
            _murdererController.Flee = true;
        }

        public void OnExit()
        {
            
        }

        public void Tick()
        {
            
        }
    }
}