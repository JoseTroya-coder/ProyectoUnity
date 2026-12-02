using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("Tipo de coleccionable")]
    public bool isBigCollectible = false;

    [Header("Pequeno")]
    public int smallPoints = 10;
    public AudioClip smallCollectSound;

    [Header("Grande")]
    public int bigPoints = 50;
    public AudioClip bigCollectSound;

    [Header("Volumen")]
    [Range(0f, 1f)]
    public float volume = 1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            int pointsToAdd = isBigCollectible ? bigPoints : smallPoints;
            AudioClip soundToPlay = isBigCollectible ? bigCollectSound : smallCollectSound;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(pointsToAdd);
            }

            if (soundToPlay != null)
            {
                Vector3 soundPos = Camera.main != null ? Camera.main.transform.position : transform.position;
                AudioSource.PlayClipAtPoint(soundToPlay, soundPos, volume);
            }

            Destroy(gameObject);
        }
    }
}