using System;
using System.Collections;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{

    [SerializeField] float moveSpeed = 1f;
    [SerializeField] Vector2 dyingKnockback = new Vector2(10f, 5f);

    Rigidbody2D myRigidbody;
    CapsuleCollider2D bodyCollider;
    SpriteRenderer spriteRenderer;
    Animator animator;
    bool isAlive = true;
    
    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent <CapsuleCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!isAlive) return;
        myRigidbody.linearVelocity = new Vector2(moveSpeed, myRigidbody.linearVelocity.y);
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Bullet"))
        {
            StartCoroutine(DieCoroutine(collider));
        }
    }
    
    void OnTriggerExit2D(Collider2D collider)
    {
        moveSpeed = -moveSpeed;
        FlipSprite();
    }

    void FlipSprite()
    {
        transform.localScale = new Vector2(Mathf.Sign(moveSpeed), transform.localScale.y);
    }
    
    IEnumerator DieCoroutine(Collider2D collider)
    {
        Rigidbody2D colliderRB = collider.GetComponent<Rigidbody2D>();
        float colliderDirection = Mathf.Sign(colliderRB.linearVelocity.x);
        spriteRenderer.color = Color.red;
        myRigidbody.linearVelocity = new Vector2(Math.Abs(dyingKnockback.x) * colliderDirection, dyingKnockback.y);
        animator.enabled = false;
        Destroy(gameObject, 0.1f);
        isAlive = false;
        yield return new WaitForSeconds(0.1f);
    }
}
