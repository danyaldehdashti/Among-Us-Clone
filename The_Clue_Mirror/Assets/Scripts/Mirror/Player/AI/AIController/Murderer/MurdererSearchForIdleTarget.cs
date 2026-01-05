using UnityEngine;

namespace AI.Murderer
{
    public class MurdererSearchForIdleTarget : IState
    {
        private MurdererController _murdererController;

        public MurdererSearchForIdleTarget(MurdererController murdererController) => _murdererController = murdererController;

        public void OnEnter()
        {
        }

        public void OnExit()
        {

        }

        public void Tick() => _murdererController.Target = ChooseAnIdleObject();
        private GameObject ChooseAnIdleObject()
        {
            var randomIndex = Random.Range(0, IdleObject.allIdles.Count);
            var randomIdleObject = IdleObject.allIdles[randomIndex];
            return randomIdleObject.gameObject;
        }
    }
}