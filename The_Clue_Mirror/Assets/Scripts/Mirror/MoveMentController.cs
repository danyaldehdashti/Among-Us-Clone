using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveMentController : NetworkBehaviour
{
    [SyncVar]
    private uint parentNetId;
    public uint ParentNetId 
    {
        get => parentNetId;
        [Server] 
        set => parentNetId = value; 
    }

    [SyncVar]
    [SerializeField]
    private float speed = 1.5f;
    public float Speed 
    { 
        get => speed;
        [Server]
        set => speed = value;
    }
    protected Joystick joystick;

    [SerializeField] private GameObject joystickPrefab;

    private Rigidbody2D myRigidBody;

    public Vector2 movement;

    [HideInInspector] public Animator animator;

    GameObject playerCanvas;



    /// <summary>
    /// This Is Used At The Start Of Game for disabling movement till the animation is done
    /// </summary>
    public bool ableToMove = false;
    private static readonly int Walk = Animator.StringToHash("walk");



    public override void OnStartClient()
    {
        base.OnStartClient();

        var parentGameObject = NetworkClient.spawned[ParentNetId];

        gameObject.transform.SetParent(parentGameObject.transform);
        gameObject.transform.localPosition = Vector2.zero;
        if (!netIdentity.hasAuthority)
            return;


        myRigidBody = parentGameObject.GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();

        playerCanvas = parentGameObject.GetComponent<CharacterUIHandler>().myCanvas;
        var fetchedJoystick = playerCanvas.GetComponentInChildren<FixedJoystick>();
        if (fetchedJoystick == null)
        {
            GameObject instantiatedJoystick = Instantiate(joystickPrefab, playerCanvas.transform);
            joystick = instantiatedJoystick.GetComponent<FixedJoystick>();
        }

        else
        {
            joystick = fetchedJoystick;
        }

        GetComponent<NetworkAnimator>().animator = animator;
    }

    private void FixedUpdate()
    {
        if (!netIdentity.hasAuthority)
            return;
        if (!ableToMove) return;

        movement.x = joystick.Horizontal;
        movement.y = joystick.Vertical;

        if (movement.x > 0)
        {
            animator.SetBool(Walk, true);
            transform.rotation = Quaternion.Euler(0, -180f, 0);
        }
        else if (movement.x < 0)
        {
            animator.SetBool(Walk, true);
            transform.rotation = Quaternion.Euler(0, 0, 0);

        }
        else
        {
            animator.SetBool(Walk, false);

        }
        myRigidBody.velocity = new Vector2(movement.x * Speed, movement.y * Speed);
    }
}
