using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 5f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip jumpSound;

    [Header("Vida")]
    public int maxHealth = 3;
    private int currentHealth;
    private bool isGameOver;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private float moveInput;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        currentHealth = maxHealth;
        isGameOver = false;
    }

    void Update()
    {
        if (isGameOver)
            return;

        moveInput = Input.GetAxis("Horizontal");

        if (moveInput > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            if (audioSource != null && jumpSound != null)
                audioSource.PlayOneShot(jumpSound);
        }

        if (anim != null)
        {
            anim.SetBool("isMoving", Mathf.Abs(moveInput) > 0.01f);
            anim.SetBool("isJumping", !isGrounded);
        }
    }

    void FixedUpdate()
    {
        if (isGameOver)
            return;

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }

    public void TakeDamage(int damage = 1)
    {
        if (currentHealth <= 0)
        {
            isGameOver = true;
            moveInput = 0f;

            if (rb != null)
                rb.linearVelocity = Vector2.zero;

            GameManager gm = GameManager.Instance != null ? GameManager.Instance : Object.FindAnyObjectByType<GameManager>();
            if (gm != null)
                gm.GameOver();
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}