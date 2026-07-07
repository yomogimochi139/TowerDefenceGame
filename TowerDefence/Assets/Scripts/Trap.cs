using UnityEngine;

public class Trap : MonoBehaviour
{
    [Range(0f, 1f)]
    public float speedReductionMultiplier = 0.5f;

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.currentSpeed = enemy.baseSpeed * speedReductionMultiplier;
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.currentSpeed = enemy.baseSpeed;
            }
        }
    }

    void OnDestroy()
    {
        Collider2D[] colliders = Physics2D.OverlapBoxAll(transform.position, transform.localScale, 0f);
        foreach (var col in colliders)
        {
            if (col.CompareTag("Enemy"))
            {
                Enemy enemy = col.GetComponent<Enemy>();
                if (enemy != null) enemy.currentSpeed = enemy.baseSpeed;
            }
        }
    }
}