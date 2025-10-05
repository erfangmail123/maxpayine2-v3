
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
public class EnemyAdvanced : MonoBehaviour
{
    public float maxHealth = 100f;
    float health;
    public Transform eyePoint;
    public float viewDistance = 20f;
    public float viewAngle = 60f;
    public float fireRate = 1f;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 30f;
    public GameObject ragdollPrefab;

    Animator animator;
    Transform player;
    float lastFire;

    void Awake()
    {
        health = maxHealth;
        animator = GetComponent<Animator>();
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;
    }

    void Update()
    {
        if (!player || !eyePoint) return;
        Vector3 dir = (player.position - eyePoint.position).normalized;
        float dist = Vector3.Distance(player.position, eyePoint.position);
        if (dist <= viewDistance)
        {
            float ang = Vector3.Angle(eyePoint.forward, dir);
            if (ang <= viewAngle * 0.5f)
            {
                RaycastHit hit;
                if (Physics.Raycast(eyePoint.position, dir, out hit, viewDistance))
                {
                    if (hit.transform == player || hit.transform.root == player)
                    {
                        // can see player
                        LookAtPlayer();
                        TryFire();
                    }
                }
            }
        }
    }

    void LookAtPlayer()
    {
        Vector3 to = player.position - transform.position;
        to.y = 0;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), Time.deltaTime * 5f);
        if (animator) animator.SetBool("isAlert", true);
    }

    void TryFire()
    {
        if (Time.time <= lastFire + (1f / Mathf.Max(0.0001f, fireRate))) return;
        lastFire = Time.time;
        if (bulletPrefab && firePoint)
        {
            var b = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            var rb = b.GetComponent<Rigidbody>();
            if (rb) rb.velocity = firePoint.forward * bulletSpeed;
        }
    }

    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 force)
    {
        health -= amount;
        if (health <= 0) Die(hitPoint, force);
        else
        {
            // flinch, play hit animation
            if (animator) animator.SetTrigger("hit");
        }
    }

    void Die(Vector3 hitPoint, Vector3 force)
    {
        if (ragdollPrefab)
        {
            var r = Instantiate(ragdollPrefab, transform.position, transform.rotation);
            var rb = r.GetComponentInChildren<Rigidbody>();
            if (rb) rb.AddForce(force, ForceMode.Impulse);
        }
        Destroy(gameObject);
    }
}
