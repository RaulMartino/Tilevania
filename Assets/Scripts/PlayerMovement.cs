using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    Vector2 moveInput;
    Rigidbody2D playerRigidbody;
    Animator animator;
    CapsuleCollider2D bodyCollider;
    BoxCollider2D feetCollider;
    LayerMask groundMask;
    SpriteRenderer spriteRenderer;
    Vector2 originalBodyColliderSize;
    Vector2 rollingBodyColliderSize;

    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float jumpSpeed = 10f;
    [SerializeField] float climbSpeed = 5f;
    [SerializeField] float rollSpeed = 5f;
    [SerializeField] Vector2 dyingKnockback = new Vector2(10f, 5f);
    [SerializeField] GameObject bullet;
    [SerializeField] Transform gunTransform;
    bool hasHorizontalSpeed;
    bool isRolling;
    bool isAlive;
    float standardGravityScale;

    void Start()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        bodyCollider = GetComponent<CapsuleCollider2D>();
        feetCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        standardGravityScale = playerRigidbody.gravityScale;
        groundMask = LayerMask.GetMask("Ground");
        isAlive = true;
        originalBodyColliderSize = bodyCollider.size;
        rollingBodyColliderSize = new Vector2(originalBodyColliderSize.x, originalBodyColliderSize.y * 0.6f);

    }

    void Update()
    {
        Die();
        if (!isAlive) return;
        if (isRolling) return;
        Run();
        FlipSprite();
        Climb();
        Swim();
    }

    void OnMove(InputValue value)
    {
        if (!isAlive) return;
        moveInput = value.Get<Vector2>();
    }

    void OnJump(InputValue value)
    {
        if (!isAlive) return;
        if (!feetCollider.IsTouchingLayers(groundMask)) return;

        if (value.isPressed)
        {
            playerRigidbody.linearVelocity += new Vector2(0f, jumpSpeed);
        }
    }

    void OnRoll(InputValue value)
    {
        if (!isAlive || isRolling) return;
        StartCoroutine(RollRoutine());
    }

    IEnumerator RollRoutine()
    {
        isRolling = true;
        animator.SetBool("isRolling", true);

        bodyCollider.size = rollingBodyColliderSize;

        playerRigidbody.linearVelocity = new Vector2(transform.localScale.x * rollSpeed, 4f);
        yield return new WaitForSeconds(0.5f);

        bodyCollider.size = originalBodyColliderSize;
        isRolling = false;
        animator.SetBool("isRolling", false);
    }

    void OnAttack(InputValue value)
    {
        if (!isAlive) return;
        Instantiate(bullet, gunTransform.position, bullet.transform.rotation);
    }

    void Run()
    {
        Vector2 playerVelocity = new Vector2(moveInput.x * moveSpeed, playerRigidbody.linearVelocity.y);
        playerRigidbody.linearVelocity = playerVelocity;

        hasHorizontalSpeed = Math.Abs(playerRigidbody.linearVelocity.x) > Mathf.Epsilon;
        animator.SetBool("isRunning", hasHorizontalSpeed);
    }

    void FlipSprite()
    {
        hasHorizontalSpeed = Math.Abs(playerRigidbody.linearVelocity.x) > Mathf.Epsilon;
        if (!hasHorizontalSpeed) return;
        transform.localScale = new Vector2(Mathf.Sign(playerRigidbody.linearVelocity.x), transform.localScale.y);
    }

    void Climb()
    {
        LayerMask climbingMask = LayerMask.GetMask("Climbing");
        bool isTouchingClimbable = bodyCollider.IsTouchingLayers(climbingMask);
        bool hasVerticalVelocity = Math.Abs(playerRigidbody.linearVelocity.y) > Mathf.Epsilon;
        if (isTouchingClimbable)
        {
            animator.SetBool("isClimbing", hasVerticalVelocity && !bodyCollider.IsTouchingLayers(groundMask));
            playerRigidbody.gravityScale = 0f;
            playerRigidbody.linearVelocity = new Vector2(playerRigidbody.linearVelocity.x, moveInput.y * climbSpeed);
        }
        else
        {
            animator.SetBool("isClimbing", false);
            playerRigidbody.gravityScale = standardGravityScale;
        }
    }

    void Die()
    {
        if (!isAlive) return;
        LayerMask damageMask = LayerMask.GetMask("Enemies", "Hazards");
        if (bodyCollider.IsTouchingLayers(damageMask))
        {
            isAlive = false;
            StartCoroutine(DieCoroutine());
        }
    }

    IEnumerator DieCoroutine()
    {
        animator.SetTrigger("Dying");
        playerRigidbody.linearVelocity = new Vector2(dyingKnockback.x * -Mathf.Sign(transform.localScale.x), dyingKnockback.y);
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.5f);
        GameSession currentGameSession = FindAnyObjectByType<GameSession>();
        playerRigidbody.linearVelocity = new Vector2(0f, 0f);
        currentGameSession.ProcessPlayerDeath();
    }
    void Swim()
    {
        LayerMask waterMask = LayerMask.GetMask("Water");
        if (bodyCollider.IsTouchingLayers(waterMask))
        {
            spriteRenderer.color = Color.lightBlue;
        } else {
            spriteRenderer.color = Color.white;
        }
    }
    
}
