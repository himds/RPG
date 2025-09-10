using System;
using Unity.VisualScripting;
using UnityEditor.Tilemaps;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private float xinput;
    public float movespeed;
    public Animator animator;
    public Rigidbody2D rb;
    private int facingDir = 1;
    private bool facingRight=true;
    private bool isGround;
    [Header("Dash")]
    [SerializeField] private float dashDuration;
    [SerializeField] private float dashTime;
    [SerializeField] private float dashSpeed;
    [SerializeField] private float dashCooldown;
    [SerializeField] private float dashCooldownTimer;
    [Header("Collision info")]
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private float groundCheckDistance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();   
        animator = GetComponentInChildren<Animator>();    
    }

    // Update is called once per frame
    void Update()
    {

        CheckInput();
        MoveMethod();
        
        CollisionCheck();
        FlipController();
        AnimatorControllers();
        dashTime -= Time.deltaTime;
        dashCooldownTimer -= Time.deltaTime;

    }

    private void CollisionCheck()
    {
        isGround = Physics2D.Raycast(transform.position, Vector3.down, groundCheckDistance, whatIsGround);
    }

    private void CheckInput()
    {
        xinput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.R))
        {
            Flip();
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
        if (Input.GetKeyDown(KeyCode.LeftShift) && dashCooldownTimer < 0)
        {
            dashCooldownTimer = dashCooldown;
            dashTime = dashDuration;
        }

    }

    private void Jump()
    {
        if (isGround)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 10);
        }
    }

    private void MoveMethod()
    {
        if (dashTime > 0)
        {
            rb.linearVelocity = new Vector2(xinput * movespeed *dashSpeed,0);
        }
        else
        {
            rb.linearVelocity = new Vector2(xinput * movespeed, rb.linearVelocity.y);
        }
        
    }

    
    private void AnimatorControllers()
    {
        bool ismoving = rb.linearVelocity.x != 0;
        animator.SetFloat("tVeloctiy",rb.linearVelocity.y);
        animator.SetBool("ismoving", ismoving);
        animator.SetBool("isGround", isGround);
        animator.SetBool("isDashing", dashTime > 0);
    }

    private void Flip() {
        facingDir = facingDir * -1;
        facingRight = !facingRight;
        transform.Rotate(0,180,0);
    }
    private void FlipController()
    {
        if (rb.linearVelocity.x > 0 && !facingRight)
        {
            Flip();
        }
        else if (rb.linearVelocity.x < 0 && facingRight)
        {
            Flip();
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x, transform.position.y-groundCheckDistance));
    }
}
