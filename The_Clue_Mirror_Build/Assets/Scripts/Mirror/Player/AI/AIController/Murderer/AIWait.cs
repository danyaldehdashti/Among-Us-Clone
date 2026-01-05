using Pathfinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace AI.Murderer
{
    public class AIWait : IState
    {
        private MurdererController _murdererController;
        private AIDestinationSetter _aIDestinationSetter;
        private Animator _animator;
        private AIPath _aIPath;
        private static readonly int Walk = Animator.StringToHash("walk");

        public AIWait(MurdererController murdererController, AIDestinationSetter aIDestinationSetter, Animator animator, AIPath aIPath)
        {
            _murdererController = murdererController;
            _aIDestinationSetter = aIDestinationSetter;
            _animator = animator;
            _aIPath = aIPath;
        }

        public void OnEnter()
        {
            _aIDestinationSetter.target = null;
            _murdererController.Target = null;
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
