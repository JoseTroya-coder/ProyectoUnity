using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public int damage = 1;
    public bool instantGameOver = false;
    public AudioSource audioSource;
    public AudioClip crashSound;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            HitPlayer(collision.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            HitPlayer(other.gameObject);
        }
    }

    private void HitPlayer(GameObject playerObj)
    {
        PlayCrashSound();

        PlayerController player = playerObj.GetComponent<PlayerController>();
        if (player != null)
        {
            int appliedDamage = instantGameOver ? player.maxHealth : damage;
            player.TakeDamage(appliedDamage);
        }

        if (instantGameOver)
        {
            GameManager gm = GameManager.Instance != null ? GameManager.Instance : Object.FindAnyObjectByType<GameManager>();
            if (gm != null)
            {
                gm.GameOver();
            }
        }
    }

    private void PlayCrashSound()
    {
        if (audioSource != null && crashSound != null)
            audioSource.PlayOneShot(crashSound);
        else if (crashSound != null)
            AudioSource.PlayClipAtPoint(crashSound, transform.position);
    }
}