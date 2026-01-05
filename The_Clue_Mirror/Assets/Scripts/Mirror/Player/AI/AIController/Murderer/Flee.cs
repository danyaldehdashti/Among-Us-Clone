using Pathfinding;
using UnityEngine;

namespace AI.Murderer
{
    public class Flee : IState
    {
        private MurdererController _murdererController;
        private AIDestinationSetter _aIDestinationSetter;
        private AIPath _aIPath;
        private Animator _animator;
        private GameObject _fleeTarget;
        private GameObject _characterObject;

        private static readonly int Walk = Animator.StringToHash("walk");
        public Flee(MurdererController murdererController, AIDestinationSetter aIDestinationSetter, AIPath aIPath, Animator animator)
        {
            _murdererController = murdererController;
            _aIDestinationSetter = aIDestinationSetter;
            _aIPath = aIPath;
            _animator = animator;
            _characterObject = _animator.gameObject;
        }

        public void OnEnter()
        {
            Debug.Log("Entering Flee");
            _murdererController.Flee = true;
            var maxDistance = 0f;
            GameObject maxDistanceIdleObject = null;
            foreach(var IdleObject in IdleObject.allIdles)
            {
                var distanceToIdleObject = Vector3.Distance(_murdererController.transform.position, IdleObject.transform.position);
                if (maxDistance< distanceToIdleObject)
                {
                    maxDistance = distanceToIdleObject;
                    maxDistanceIdleObject = IdleObject.gameObject;
                }

            }
            _fleeTarget = maxDistanceIdleObject;
            _murdererController.FleeTarget = maxDistanceIdleObject;

            _aIPath.canMove = true;
            _aIDestinationSetter.target = _fleeTarget.transform;
        }

        public void OnExit()
        {
            _fleeTarget = null;
            _murdererController.FleeTarget = null;
            _aIDestinationSetter.target = null;
            _murdererController.Flee = false;
        }

        public void Tick()
        {
            if (_fleeTarget == null) return;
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