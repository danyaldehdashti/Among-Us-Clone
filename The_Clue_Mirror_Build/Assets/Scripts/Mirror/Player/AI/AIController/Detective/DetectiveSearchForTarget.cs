using UnityEngine;

namespace AI.Detective
{
    public class DetectiveSearchForTarget : IState
    {
        private DetectiveController _controller;
        public DetectiveSearchForTarget(DetectiveController detectiveController) => _controller = detectiveController;

        public void Tick()
        {
            var target = ChooseATarget();
            //No Task returned
            if (target == null)
            {
                target = ChooseAnIdleObject();
                _controller.Idle = true;
            }
            else
            {
                if (target.TryGetComponent<IAIFinishable>(out var finishableTask))
                    _controller.AIFinishable = finishableTask;
                else
                    _controller.AIFinishable = null;
            }
            _controller.Target = target;
        }
        private GameObject ChooseAnIdleObject()
        {
            var randomIndex = Random.Range(0, IdleObject.allIdles.Count);
            var randomIdleObject = IdleObject.allIdles[randomIndex];
            return randomIdleObject.gameObject;
        }
        private GameObject ChooseATarget()
        {
            foreach (var bomb in Bomb.allBombs)
            {
                if (bomb.IsActive && !bomb.IsDefused)
                {
                    return bomb.gameObject;
                }
            }
            foreach (var lightFix in LightFix.allLightFixes)
            {
                if (lightFix.IsActive && !lightFix.IsCompleted)
                    return lightFix.gameObject;
            }
            foreach (var task in TaskObject.allTaskObjects)
            {
                if (task.Task == null) continue;
                if (!task.IsCompleted && task.Task.detectiveID == _controller.Handler.InGameID)
                    return task.gameObject;
            }

            return null;
        }
        public void OnEnter() { }
        public void OnExit() { }
    }
}