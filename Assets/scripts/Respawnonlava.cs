using UnityEngine;

public class RespawnOnLava : MonoBehaviour
{
    [Header("Respawn Settings")]
    [Tooltip("The transform the player will be moved to on death.")]
    public Transform respawnPoint;

    [Tooltip("Tag used to identify lava/hazard objects.")]
    public string lavaTag = "Lava";

    [Header("Optional Effects")]
    [Tooltip("Reset velocity so the player doesn't keep falling/moving after respawn.")]
    public bool resetVelocityOnRespawn = true;

    [Tooltip("Optional: play a sound or particle effect on death. Leave empty to skip.")]
    public AudioClip deathSound;

    private AudioSource audioSource;
    private Rigidbody rb3D;
    private Rigidbody2D rb2D;
    private CharacterController charController;

    void Awake()
    {
        rb3D = GetComponent<Rigidbody>();
        rb2D = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        charController = GetComponent<CharacterController>();
    }

    // --- 3D Physics ---
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(lavaTag))
        {
            Respawn();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(lavaTag))
        {
            Respawn();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(lavaTag))
        {
            Respawn();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(lavaTag))
        {
            Respawn();
        }
    }

    private void Respawn()
    {
        if (respawnPoint == null)
        {
            Debug.LogWarning("RespawnOnLava: No respawn point assigned!");
            return;
        }

        if (charController != null)
        {
            charController.enabled = false;
        }

        transform.position = respawnPoint.position;
        transform.rotation = respawnPoint.rotation;

        if (charController != null)
        {
            charController.enabled = true;
        }
        if (resetVelocityOnRespawn)
        {
            if (rb3D != null)
            {
                rb3D.linearVelocity = Vector3.zero;
                rb3D.angularVelocity = Vector3.zero;
            }
            if (rb2D != null)
            {
                rb2D.linearVelocity = Vector2.zero;
                rb2D.angularVelocity = 0f;
            }
        }
        if (deathSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        Debug.Log("Player touched lava — respawned at " + respawnPoint.position);
    }
}