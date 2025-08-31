using UnityEngine;

public class BallActions : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Rigidbody2D rb;
    public float speed;
    public float originalspeed;
    [SerializeField] float minSpeed;
    public Transform paddlePosition;
    public AudioClip paddlehit;
    public AudioClip upgradehit;
    public AudioSource audiosource;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        GameManager.instance.BallCreated();
        audiosource = GetComponent<AudioSource>();
    }

    void Update()
    {
        rb.linearVelocity = rb.linearVelocity.normalized*speed;
    }
    public void SetPaddlePos(Transform pos)
    {
        paddlePosition = pos;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        CorrectBallVelocity(); // checks if ball is struck in parallel position and corrects it
        if (other.collider.CompareTag("Paddle"))
        {
            float hitPoint = (transform.position.x - other.transform.position.x) / other.collider.bounds.size.x;
            Vector2 dir = new Vector2(hitPoint, 1).normalized;
            rb.linearVelocity = dir * speed;
            audiosource.PlayOneShot(paddlehit);
        }
        if (other.collider.CompareTag("Bricks"))
        {
            GameManager.instance.BrickDestroyed();
            Destroy(other.gameObject);
        }
        if (other.collider.CompareTag("SpecialBricks"))
        {
            GameManager.instance.BrickDestroyed();
            Destroy(other.gameObject);
            audiosource.PlayOneShot(upgradehit);
        }

    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EndLine"))
        {
            //Crap code
            // GameManager.instance.BallDestroyed();
            // if (GameManager.instance.ballCount == 0)
            // {
            //     if (UIManager.instance.isgameoverActive || UIManager.instance.islevelclearedActive)
            //     {
            //         UIManager.instance.storeBall(gameObject);
            //         gameObject.SetActive(false);
            //     }
            //     else
            //     {
            //         GetNewBall();
            //     }

            // }
            // else
            // {
            //     Destroy(gameObject);
            // }
            GameManager.instance.HandleBallLost(gameObject);

        }
    }
    
    void OnEnable()
    {
        speed = originalspeed;
        if (paddlePosition != null)
        {
            transform.position = new Vector2(paddlePosition.position.x, paddlePosition.position.y + 1);
        }
        rb.linearVelocity = Vector2.up.normalized * speed;
    }
    public void SetNewBallPosition()
    {
        Vector2 ballPosition = new Vector2(paddlePosition.position.x, paddlePosition.position.y + 1);
        transform.position = ballPosition;
        rb.linearVelocity = Vector2.up.normalized * speed;
        GameManager.instance.BallCreated();
    }
    public void CorrectBallVelocity()
    {
        Vector2 currentVelocity = rb.linearVelocity;
        Vector2 newVelocity = currentVelocity;

        // Check and correct the X component
        if (Mathf.Abs(currentVelocity.x) < minSpeed)
        {
            // Reverse direction if too slow, or set it to min speed if it's zero
            newVelocity.x = Mathf.Sign(currentVelocity.x) * minSpeed;
            if (currentVelocity.x == 0)
            {
                newVelocity.x = -minSpeed; // Give it a push in other direction
            }
        }

        // Check and correct the Y component
        if (Mathf.Abs(currentVelocity.y) < minSpeed)
        {
            // Reverse direction if too slow, or set it to min speed if it's zero
            newVelocity.y = Mathf.Sign(currentVelocity.y) * minSpeed;
            if (currentVelocity.y == 0)
            {
                newVelocity.y = -minSpeed;
            }
        }

        // Normalize the vector to maintain the overall speed
        rb.linearVelocity = newVelocity.normalized * speed;
    }


}
