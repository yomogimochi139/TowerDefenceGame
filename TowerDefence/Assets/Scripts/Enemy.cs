using UnityEngine;

public class Enemy : MonoBehaviour
{
    [HideInInspector]
    public Transform[] waypoints;
    public float baseSpeed = 2f;
    [HideInInspector]
    public float currentSpeed;

    public int maxHealth = 10;
    private int currentHealth;

    private int currentPointIndex = 0;

    void Start()
    {
        currentSpeed = baseSpeed;
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        if (currentPointIndex >= waypoints.Length)
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.GameOver();
            }
            Destroy(gameObject);
            return;
        }

        Transform target = waypoints[currentPointIndex];
        transform.position = Vector3.MoveTowards(transform.position, target.position, currentSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            currentPointIndex++;
        }
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Base"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.GameOver();
            }
            Destroy(gameObject);
        }
    }
}

