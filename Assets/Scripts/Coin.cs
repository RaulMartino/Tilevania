using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] AudioClip coinPickupSFX;
    [SerializeField] int coinPoints = 100;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && collision is CapsuleCollider2D)
        {
            AudioSource.PlayClipAtPoint(coinPickupSFX, transform.position);
            GameSession gameSession = FindAnyObjectByType<GameSession>();
            gameSession.AddToScore(coinPoints);
            Destroy(gameObject);
        }
    }
}
