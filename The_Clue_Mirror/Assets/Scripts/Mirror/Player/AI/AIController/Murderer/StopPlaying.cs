using Pathfinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI.Murderer
{
    public class StopPlaying : IState
    {
        private MurdererController _murdererController;
        private AIDestinationSetter _aIDestinationSetter;
        private AIPath _aIPath;

        public StopPlaying(MurdererController murdererController, AIDestinationSetter aIDestinationSetter, AIPath aIPath)
        {
            _murdererController = murdererController;
            _aIDestinationSetter = aIDestinationSetter;
            _aIPath = aIPath;
        }

        public void OnEnter()
        {
            _murdererController.Target = null;
            _aIDestinationSetter.target = null;
            _aIPath.canMove = false;
        }

        public void OnExit()
        {

        }

        public void Tick()
        {

        }
    }
}