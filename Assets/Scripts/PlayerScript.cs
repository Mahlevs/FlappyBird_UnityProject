using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    private GameController gameController;
    private Animator animator;
    private Rigidbody2D body;

    [Header("Audio")]
    public AudioSource flapSfx;

    [Header("Movement Settings")]
    public float jumpStrength = 5f;
    public float gravityScale = 1f;
    public float tiltSpeed = 2f;
    public float minTilt = -30f;
    public float maxTilt = 45f;

    private bool hasDied;
    private float tiltAngle;
    private Quaternion targetRotation;

    void Start()
    {
        hasDied = false;
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        body.gravityScale = 0;
        targetRotation = transform.rotation;

        gameController = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameController>();
    }

    void Update()
    {
        if (GameController.hasStarted)
        {
            if (Input.GetMouseButtonDown(0) && !hasDied)
            {
                PerformFlap();
            }

            tiltAngle -= tiltSpeed * body.linearVelocity.magnitude * Time.deltaTime;
            tiltAngle = Mathf.Clamp(tiltAngle, minTilt, maxTilt);

            targetRotation.eulerAngles = new Vector3(0, 0, tiltAngle);
            transform.rotation = targetRotation;
        }
    }

    private void PerformFlap()
    {
        flapSfx.Play();
        body.linearVelocity = Vector2.up * jumpStrength;
        tiltAngle = maxTilt;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            if (!hasDied)
            {
                TriggerDeath();
            }
            tiltAngle = minTilt;
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Point"))
        {
            gameController.RefreshScoreUI(1);
            collider.enabled = false;
        }
        else if (collider.gameObject.CompareTag("Pipes") && !hasDied)
        {
            TriggerDeath();
        }
    }

    private void TriggerDeath()
    {
        hasDied = true;
        animator.speed = 0;
        gameController.HandleGameOver();
    }

    public void ActivatePlayer()
    {
        body.gravityScale = gravityScale;
        PerformFlap();
    }
}
