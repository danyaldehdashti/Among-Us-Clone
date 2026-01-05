using UnityEngine;
using Pathfinding;

namespace AI.Detective
{
    public class MoveToTarget : IState
    {
        private DetectiveController _controller;
        private AIDestinationSetter _destinationSetter;

        private AIPath _aIPath;
        private Animator _animator;
        private GameObject _characterObject;
        private static readonly int Walk = Animator.StringToHash("walk");
        public MoveToTarget(DetectiveController detectiveController,
            AIDestinationSetter aIDestinationSetter,
            AIPath aIPath,
            Animator animator)
        {
            _controller = detectiveController;
            _destinationSetter = aIDestinationSetter;

            _aIPath = aIPath;
            _animator = animator;
            _characterObject = _animator.gameObject;
        }
        public void OnEnter()
        {
            _aIPath.canMove = true;
            _destinationSetter.target = _controller.Target.transform;
        }

        public void OnExit()
        {
            _destinationSetter.target = null;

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