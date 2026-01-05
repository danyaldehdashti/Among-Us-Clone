using AI.Detective;
using Mirror;
using Pathfinding;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectiveController : MonoBehaviour
{
    private StateMachine _stateMachine;
    private float _ableToMoveCounter;
    public GameObject Target { get; set; }


    public float TimeToFinishTask { get; set; } = 5f;
    public AIHandler Handler { get; private set; }
    public AIDestinationSetter AIDestinationSetter { get; private set; }
    
    public AITaskHandler AITaskHandler { get; private set; }
    public AIDeath AIDeath { get; private set; }
    public AIPath AIPath { get; private set; }
    public GameManager GameManager { get; private set; }
    public Animator Animator { get; private set; }
    public IAIFinishable AIFinishable { get; set; }

    public bool AbleToMove { get; private set; } = false;
    public bool Idle { get;  set; } = false; 

    private void Awake()
    {
        
        Handler = GetComponent<AIHandler>();
        AIDestinationSetter = GetComponent<AIDestinationSetter>();
        AITaskHandler = GetComponent<AITaskHandler>();
        AIDeath = GetComponent<AIDeath>();
        AIPath = GetComponent<AIPath>();
        GameManager = FindObjectOfType<GameManager>();
        var characterObject = GetComponent<CharacterHandlerBehaviour>().myCharacter;
        characterObject.GetComponent<NetworkTransform>().clientAuthority = false;
        Animator = characterObject.GetComponent<Animator>();
        _stateMachine = new StateMachine();
        _ableToMoveCounter = 0f;

        var searchForTarget = new DetectiveSearchForTarget(this);
        var moveToTarget = new MoveToTarget(this,AIDestinationSetter,AIPath,Animator);
        var doTask = new DoTask(this,AITaskHandler,TimeToFinishTask,Animator);
        var waitForGameToBegin = new AIWait(this,AIDestinationSetter,Animator,AIPath);
        var stopPlaying = new StopPlaying(this,AIDestinationSetter,AIPath);

        At(moveToTarget, searchForTarget, TaskDoneBeforeDoing());
        At(searchForTarget, moveToTarget, HasTask());
        At(searchForTarget, moveToTarget, IdlingAround());
        At(moveToTarget, searchForTarget, IdleTargetReached());
        At(moveToTarget,doTask,TaskReached());
        At(doTask,searchForTarget,HasNoTarget());
        At(waitForGameToBegin, searchForTarget, CanPlay());

        _stateMachine.AddAnyTransition(waitForGameToBegin, CannotPlay());
        _stateMachine.AddAnyTransition(stopPlaying, Dead());
        void At(IState from, IState to, Func<bool> condition) => _stateMachine.AddTransition(from, to, condition);

        Func<bool> HasTask() => () => Target != null && Idle == false;
        Func<bool> IdlingAround() => () => Target != null && Idle == true;
        Func<bool> IdleTargetReached() => () =>
            Target != null && Idle==true && Vector3.Distance(transform.position, Target.transform.position) < 3f;
        Func<bool> TaskReached() => () => 
            Target != null && Idle == false && Vector3.Distance(transform.position, Target.transform.position) < 3f;
        Func<bool> HasNoTarget() => () => Target == null;
        Func<bool> CanPlay() => () => AbleToMove && GameManager.gameIsRunning;
        Func<bool> CannotPlay() => () => !GameManager.gameIsRunning && !(AIDeath.IsDead || AIDeath.KickedByVote);
        Func<bool> Dead() => () =>  AIDeath.IsDead || AIDeath.KickedByVote;
        Func<bool> TaskDoneBeforeDoing() => () => AIFinishable != null && AIFinishable.IsFinished();

        _stateMachine.SetState(waitForGameToBegin);
    }

    IEnumerator  Start()
    {
        while(_ableToMoveCounter < 6.5f)
        {
            _ableToMoveCounter += Time.deltaTime;
            yield return null;
        }
        AbleToMove = true;
    }

    private void Update() => _stateMachine.Tick();

}
