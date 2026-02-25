using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 20f;
    Rigidbody2D myRigidbody;
    PlayerMovement player;
    float shootingDirection;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        player = FindFirstObjectByType<PlayerMovement>();
        shootingDirection = Math.Sign(player.transform.localScale.x); 
    }

    void Update()
    {
        myRigidbody.linearVelocity = new Vector2(bulletSpeed * shootingDirection, 0f);
    }

    void OnTriggerEnter2D(Collider2D trigger)
    {
        Destroy(gameObject, 0.05f);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject, 0.1f);
    }
}
