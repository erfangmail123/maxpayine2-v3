using UnityEngine;

public class SimpleEnemyAI : MonoBehaviour
{
    public float health = 100f;
    public Transform patrolPoint;
    public float speed = 2f;
    Transform player;
    bool alerted = false;

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;
    }

    void Update()
    {
        if (!player) return;
        float dist = Vector3.Distance(transform.position, player.position);
        if (dist < 15f) alerted = true;

        if (alerted)
        {
            Vector3 dir = (player.position - transform.position).normalized;
            dir.y = 0;
            transform.position += dir * speed * Time.deltaTime;
            transform.forward = Vector3.Slerp(transform.forward, dir, Time.deltaTime * 5f);
        }
        else if (patrolPoint)
        {
            Vector3 dir = (patrolPoint.position - transform.position).normalized;
            dir.y = 0;
            transform.position += dir * (speed * 0.5f) * Time.deltaTime;
            transform.forward = Vector3.Slerp(transform.forward, dir, Time.deltaTime * 2f);
        }
    }

    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 force)
    {
        health -= amount;
        if (health <= 0) Die();
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
