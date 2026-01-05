using Pathfinding;

namespace AI.Detective
{
    public class StopPlaying : IState
    {
        private DetectiveController _detectiveController;
        private AIDestinationSetter _aIDestinationSetter;
        private AIPath _aIPath;

        public StopPlaying(DetectiveController detectiveController, AIDestinationSetter aIDestinationSetter, AIPath aIPath)
        {
            _detectiveController = detectiveController;
            _aIDestinationSetter = aIDestinationSetter;
            _aIPath = aIPath;
        }

        public void OnEnter()
        {
            _detectiveController.Target = null;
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