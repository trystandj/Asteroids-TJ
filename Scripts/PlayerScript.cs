using UnityEngine;



[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    public GameManager gameManager;
    private Rigidbody2D rb;

    [SerializeField]
    public Bullet bulletPrefab;

    public float thrustSpeed = 1f;
    public bool thrusting { get; private set; }

    public float rotationSpeed = 0.1f;
    private float turnDirection;

    public float respawnDelay = 3f;
    public float respawnInvulnerability = 3f;

    public bool screenWrapping = true;
    private Bounds screenBounds;
    
    public AudioManager audioManager;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }




    private void Update()
    {
        thrusting = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) {
            turnDirection = 1f;
        } else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) {
            turnDirection = -1f;
        } else {
            turnDirection = 0f;
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) {
            Shoot();
        }
    }

    private void FixedUpdate()
    {
        if (thrusting) {
            rb.AddForce(transform.up * thrustSpeed);
        }

        if (turnDirection != 0f) {
            rb.AddTorque(rotationSpeed * turnDirection);
        }


    }

    private void ScreenWrap()
    {
        // Move to the opposite side of the screen if the player exceeds the bounds
        if (rb.position.x > screenBounds.max.x + 0.5f) {
            rb.position = new Vector2(screenBounds.min.x - 0.5f, rb.position.y);
        }
        else if (rb.position.x < screenBounds.min.x - 0.5f) {
            rb.position = new Vector2(screenBounds.max.x + 0.5f, rb.position.y);
        }
        else if (rb.position.y > screenBounds.max.y + 0.5f) {
            rb.position = new Vector2(rb.position.x, screenBounds.min.y - 0.5f);
        }
        else if (rb.position.y < screenBounds.min.y - 0.5f) {
            rb.position = new Vector2(rb.position.x, screenBounds.max.y + 0.5f);
        }
    }

    private void Shoot()
    {
        AudioManager.Instance.PlaySound(AudioManager.Instance.shootClip);
        Bullet bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
        bullet.Shoot(transform.up);
        
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;

            gameObject.SetActive(false);

            gameManager.PlayerDied();
        }
    }

    public void EndInvulnerability()
    {
        gameObject.layer = LayerMask.NameToLayer("player");
    }


}