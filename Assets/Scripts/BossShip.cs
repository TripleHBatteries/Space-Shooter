using System.Collections;
using UnityEngine;

public class BossShip : MonoBehaviour
{
    public float speed = 0.3f;
    public float offset = 0.6f;
    public ObjectPooler missilePool;

    [SerializeField] public float health = 10000;
    public float healthDeplete;

    private Vector3 _direction = Vector3.right;
    private bool _isDefeated = false;

    public GameObject player;
    public GameObject GameOverScreen;
    public GameObject WinScreen;
    public HealthBar healthBar;

    private SpriteRenderer _spriteRenderer;
    private ParticleSystem _explosionParticleSys;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>(); 
        _explosionParticleSys = GetComponent<ParticleSystem>();
    }

    private void Start()
    {
        InvokeRepeating("ShootMissile", 1.0f, 2.0f);
        Time.timeScale = 1;
    }

    private void Update()
    {
        if (_isDefeated) return;

        this.transform.position += _direction * this.speed * Time.deltaTime;
        Vector3 leftEdge = Camera.main.ViewportToWorldPoint(Vector3.zero);
        Vector3 rightEdge = Camera.main.ViewportToWorldPoint(Vector3.right);

        if (_direction == Vector3.right && this.transform.position.x >= (rightEdge.x - offset))
        {
            _direction.x *= -1.0f;
        }
        else if (_direction == Vector3.left && this.transform.position.x <= (leftEdge.x + offset))
        {
            _direction.x *= -1.0f;
        }

        if (player.activeInHierarchy == false)
        {
            GameOverScreen.SetActive(true);
            Time.timeScale = 0;
            Debug.Log("Game Over");
        }
    }

    private void ShootMissile()
    {
        if (_isDefeated) return;

        GameObject missile = missilePool.GetPooledObject();
        missile.transform.position = transform.position;
        missile.SetActive(true);

        Rigidbody2D rgBody = missile.GetComponent<Rigidbody2D>();
        if (rgBody != null)
        {
            rgBody.velocity = Vector2.down * speed * 2;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_isDefeated || collision.tag != "Bullet") return;

        health -= healthDeplete;
        health = Mathf.Max(health, 0);  // Prevent health from going negative

        healthBar.TakeDamage(healthDeplete);
        
        Debug.Log("Health: " + health);

        if (health <= 0)
        {
            StartCoroutine(DefeatSequence());
        }
    }


    IEnumerator DefeatSequence()
    {
        _isDefeated = true;
        
        // Stop all missile shooting
        CancelInvoke("ShootMissile");
        
        // Hide boss sprite and play explosion
        _spriteRenderer.enabled = false;
        _explosionParticleSys.Play();
        
        // Wait for explosion to finish (3 seconds)
        yield return new WaitForSeconds(3f);
        
        // Freeze time and show win screen
        Time.timeScale = 0;
        WinScreen.SetActive(true);
        
        // Disable boss object
        gameObject.SetActive(false);
    }
}