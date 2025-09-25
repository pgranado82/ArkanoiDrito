using UnityEngine;

public class Ball : MonoBehaviour
{
    public float initialSpeed = 5f;
    private Rigidbody2D rb;
    private bool launched = false;

    private Transform paddle;
    private Vector3 offset = new Vector3(0, 0.3f, 0);

    public AudioClip bounceSound;
    private AudioSource audioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;

        audioSource = GetComponent<AudioSource>();

        paddle = GameObject.Find("Paddle").transform;

        ResetBall();
    }

    void Update()
    {
        if (!launched)
        {
            // La bola sigue al paddle
            transform.position = paddle.position + offset;

            // Lanzamiento con Space
            if (Input.GetKeyDown(KeyCode.Space))
            {
                float randomX = Random.Range(-0.3f, 0.3f); // casi vertical
                Vector2 dir = new Vector2(randomX, 1f).normalized;

                rb.linearVelocity = dir * initialSpeed;
                launched = true;
            }
        }
    }

    public void ResetBall()
    {
        rb.linearVelocity = Vector2.zero;
        launched = false;

        transform.position = paddle.position + offset;
    }

    void FixedUpdate()
    {
        if (launched)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * initialSpeed;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (bounceSound != null)
        {
            audioSource.PlayOneShot(bounceSound);
        }

        // Evitar rebotes totalmente verticales/horizontales
        Vector2 vel = rb.linearVelocity;

        if (Mathf.Abs(vel.x) < 0.05f) vel.x = vel.x < 0 ? -0.05f : 0.05f;
        if (Mathf.Abs(vel.y) < 0.05f) vel.y = vel.y < 0 ? -0.05f : 0.05f;

        rb.linearVelocity = vel.normalized * initialSpeed;
    }
}

