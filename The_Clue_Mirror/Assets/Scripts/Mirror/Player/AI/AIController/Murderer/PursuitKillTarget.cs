using Pathfinding;
using UnityEngine;

namespace AI.Murderer
{
    public class PursuitKillTarget : IState
    {
        private MurdererController _murdererController;
        private AIDestinationSetter _aIDestinationSetter;
        private AIPath _aIPath;
        private Animator _animator;
        private GameObject _characterObject;
        private static readonly int Walk = Animator.StringToHash("walk");
        public PursuitKillTarget(MurdererController murdererController, AIDestinationSetter aIDestinationSetter, AIPath aIPath, Animator animator)
        {
            _murdererController = murdererController;
            _aIDestinationSetter = aIDestinationSetter;
            _aIPath = aIPath;
            _animator = animator;
            _characterObject = _animator.gameObject;
        }

        public void OnEnter()
        {
            _aIPath.canMove = true;
            _aIDestinationSetter.target = _murdererController.KillTarget.transform;
        }

        public void OnExit()
        {
            _aIDestinationSetter.target = null;
        }

        public void Tick()
        {
            if (_aIPath.desiredVelocity.x > 0)
            {
                _animator.SetBool(Walk, true);
                _characterObject.transform.rotation = Quaternion.Euler(0, -180f, 0);
            }
            else if (_aIPath.desiredVelocity.x < 0)
            {
                _animator.SetBool(Walk, true);
                _characterObject.transform.rotation = Quaternion.Euler(0, 0, 0);

            }
        }
    }
}