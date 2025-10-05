using UnityEngine;

public class EnemyBasic : MonoBehaviour
{
    public float maxHealth = 100f;
    float health;
    public GameObject ragdollPrefab;

    private void Awake() { health = maxHealth; }

    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitForce) {
        health -= amount;
        if (health <= 0) Die(hitPoint, hitForce);
    }

    void Die(Vector3 hitPoint, Vector3 force) {
        if (ragdollPrefab) {
            var r = Instantiate(ragdollPrefab, transform.position, transform.rotation);
            var rb = r.GetComponentInChildren<Rigidbody>();
            if (rb) rb.AddForce(force, ForceMode.Impulse);
        }
        Destroy(gameObject);
    }
}
