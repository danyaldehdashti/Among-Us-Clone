using AI.Murderer;
using Mirror;
using Pathfinding;
using System;
using System.Collections;
using UnityEngine;


public class MurdererController : MonoBehaviour
{
    private StateMachine _stateMachine;
    private float _ableToMoveCounter;
    public PlayerDetector PlayerDetector { get; private set; }
    public AIDestinationSetter AIDestinationSetter { get; private set; }
    public AIDeath AIDeath { get; private set; }
    public bool AbleToMove { get; private set; } = false;
    public AIKillHandler AIKillHandler { get; private set; }
    public GameManager GameManager { get; private set; }

    
    public Animator Animator { get; private set; }
    public AIPath AIPath { get; private set; }
    /// <summary>
    /// Used For Moving To Stuff
    /// </summary>
    public GameObject Target { get; set; } = null;
    public bool Flee { get; set; } = false;
    public GameObject FleeTarget { get; set; } = null;
    public GameObject KillTarget { get; set; } = null;
    public DeathBehaviour KillTargetDeathBehaviour { get;  set; }

    private void Awake()
    {
        AIDestinationSetter = GetComponent<AIDestinationSetter>();
        AIDeath = GetComponent<AIDeath>();
        AIPath = GetComponent<AIPath>();
        PlayerDetector= GetComponentInChildren<PlayerDetector>(true);
        PlayerDetector.gameObject.SetActive(true);
        PlayerDetector.Initialize(this);
        AIKillHandler = GetComponent<AIKillHandler>();
        
        var characterObject = GetComponent<CharacterHandlerBehaviour>().myCharacter;
        characterObject.GetComponent<NetworkTransform>().clientAuthority = false;
        Animator = characterObject.GetComponent<Animator>();
        GameManager = FindObjectOfType<GameManager>();
        _stateMachine = new StateMachine();
        _ableToMoveCounter = 0f;

        var searchForIdleTarget = new MurdererSearchForIdleTarget(this);
        var moveToTarget = new MoveToIdleTarget(this, AIDestinationSetter, AIPath, Animator);
        var waitForGameToBegin = new AIWait(this, AIDestinationSetter, Animator, AIPath);
        var stopPlaying = new StopPlaying(this, AIDestinationSetter, AIPath);
        var pursuitKillTarget = new PursuitKillTarget(this, AIDestinationSetter, AIPath, Animator);
        var flee = new Flee(this, AIDestinationSetter, AIPath, Animator);
        var killTarget = new KillTarget(this, AIKillHandler);

        At(waitForGameToBegin, searchForIdleTarget, CanPlay());
        At(searchForIdleTarget, moveToTarget, IdlingAround());
        At(moveToTarget, searchForIdleTarget, IdleTargetReached());
        At(moveToTarget, pursuitKillTarget, FollowKillTarget());
        At(searchForIdleTarget, pursuitKillTarget, FollowKillTarget());
        At(pursuitKillTarget, killTarget, FinishTarget());
        At(pursuitKillTarget, flee, TargetIsDead());
        At(killTarget, flee, TargetIsDead());
        At(flee, searchForIdleTarget, FleeTargetReached());
        At(pursuitKillTarget, searchForIdleTarget, ShouldStopFollowing());


        _stateMachine.AddAnyTransition(waitForGameToBegin, CannotPlay());
        _stateMachine.AddAnyTransition(stopPlaying, Dead());

        void At(IState from, IState to, Func<bool> condition) => _stateMachine.AddTransition(from, to, condition);

        Func<bool> FleeTargetReached() => delegate ()
        {
            if (FleeTarget == null) return false;
            else
            {
                if (Vector3.Distance(transform.position, FleeTarget.transform.position) < 3f) return true;
                else return false;
            }

        };

        Func<bool> TargetIsDead() => delegate ()
        {
            if (Flee)
                return true;
            if (KillTargetDeathBehaviour == null) return false;
            return KillTargetDeathBehaviour.IsDead;
        };
        Func<bool> FinishTarget() => () => KillTarget!=null && 
            Vector3.Distance(transform.position, KillTarget.transform.position) < 3f && AIKillHandler.KillCooldownRemaining == 0;
        Func<bool> ShouldStopFollowing() => () => KillTarget != null && !PlayerDetector.Pursuit;
        Func<bool> FollowKillTarget() => () => KillTarget != null && PlayerDetector.Pursuit && AIKillHandler.KillCooldownRemaining<= 5;
        //I Wrote this function not knowing If I could Use it
        //It's copied from the detectivecontroller script
        //Func<bool> HasNoTarget() => () => Target == null;
        Func<bool> IdlingAround() => () => Target != null;
        Func<bool> IdleTargetReached() => () => Target!=null &&
            Vector3.Distance(transform.position, Target.transform.position) < 3f;
        Func<bool> CanPlay() => () => AbleToMove && GameManager.gameIsRunning;
        Func<bool> CannotPlay() => () => !GameManager.gameIsRunning && !(AIDeath.IsDead || AIDeath.KickedByVote);
        Func<bool> Dead() => () => AIDeath.IsDead || AIDeath.KickedByVote;

        _stateMachine.SetState(waitForGameToBegin);
    }


    IEnumerator Start()
    {
        while (_ableToMoveCounter < 6.5f)
        {
            _ableToMoveCounter += Time.deltaTime;
            yield return null;
        }
        AbleToMove = true;
    }
    private void Update() => _stateMachine.Tick();
}

