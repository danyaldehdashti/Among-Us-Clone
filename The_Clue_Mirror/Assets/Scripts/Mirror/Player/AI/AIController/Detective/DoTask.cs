using UnityEngine;

namespace AI.Detective
{
    public class DoTask : IState
    {
        private AITaskHandler _aITaskHandler;
        private DetectiveController _detectiveController;
        private Animator _animator;
        private static readonly int Walk = Animator.StringToHash("walk");
        private float _timeToFinishTask;
        private float _remainingTimeToDoTask;
        public DoTask(DetectiveController detectiveController, AITaskHandler aITaskHandler, float timeToFinishTask, Animator animator)
        {
            _aITaskHandler = aITaskHandler;
            _detectiveController = detectiveController;
            _timeToFinishTask = timeToFinishTask;
            _animator = animator;
        }
        public void OnEnter()
        {
            _aITaskHandler.AIFinishTask = _detectiveController.Target.GetComponent<IAIFinishTask>();
            _remainingTimeToDoTask = 0f;
            _animator.SetBool(Walk, false);
        }

        public void OnExit()
        {

        }

        public void Tick()
        {
            _remainingTimeToDoTask += Time.deltaTime;
            if (_remainingTimeToDoTask <= _timeToFinishTask) return;
            _aITaskHandler.FinishTaskForAI();
            _detectiveController.Target = null;
        }
    }
}