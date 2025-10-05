using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BasicBullet : MonoBehaviour
{
    public float damage = 25f;
    public float lifetime = 4f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision other)
    {
        var enemy = other.collider.GetComponentInParent<EnemyAdvanced>() ?? other.collider.GetComponentInParent<EnemyAdvanced>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage, transform.position, Vector3.zero);
        }
        // simple impact - destroy bullet
        Destroy(gameObject);
    }
}
