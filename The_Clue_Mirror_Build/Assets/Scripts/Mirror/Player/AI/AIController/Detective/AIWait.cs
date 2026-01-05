using Pathfinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace AI.Detective
{
    public class AIWait : IState
    {
        private readonly DetectiveController _detectiveController;
        private readonly AIDestinationSetter _aIDestinationSetter;
        private readonly AIPath _aIPath;
        private readonly Animator _animator;
        private static readonly int Walk = Animator.StringToHash("walk");
        public AIWait(DetectiveController detectiveController,
            AIDestinationSetter aIDestinationSetter,
            Animator animator,
            AIPath aIPath)
        {
            _detectiveController = detectiveController;
            _aIDestinationSetter = aIDestinationSetter;
            _animator = animator;
            _aIPath = aIPath;
        }
        public void OnEnter()
        {
            _aIDestinationSetter.target = null;
            _detectiveController.Target = null;
            _aIPath.canMove = false;
            _animator.SetBool(Walk, false);
        }

        public void OnExit()
        {

        }

        public void Tick()
        {

        }
    }
}