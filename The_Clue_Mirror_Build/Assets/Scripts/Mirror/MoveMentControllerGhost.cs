using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveMentControllerGhost : NetworkBehaviour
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

    private Rigidbody2D myRigidBody;

    public Vector2 movement;

    [HideInInspector] public Animator animator;

    [HideInInspector] public bool ableToMove = true;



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

        joystick = parentGameObject.GetComponentInChildren<FixedJoystick>();

        GetComponent<NetworkAnimator>().animator = animator;
        
    }

    private void FixedUpdate()
    {
        if (!netIdentity.hasAuthority)
            return;
        if (!ableToMove) return;
        if (joystick == null)
        {
            Debug.Log($"joystick Is NUll");
            return;
        }
        movement.x = joystick.Horizontal;
        movement.y = joystick.Vertical;

        if (movement.x > 0)
        {
            transform.rotation = Quaternion.Euler(0, -180f, 0);
        }
        else if (movement.x < 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);

        }
        myRigidBody.velocity = new Vector2(movement.x * Speed, movement.y * Speed);
    }
}

