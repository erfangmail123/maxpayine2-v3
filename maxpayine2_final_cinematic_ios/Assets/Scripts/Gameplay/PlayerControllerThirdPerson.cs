using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerControllerThirdPerson : MonoBehaviour
{
    public float walkSpeed = 4f;
    public float runSpeed = 6f;
    public float jumpSpeed = 6f;
    public float gravity = -9.81f;
    public Transform cameraPivot; // point camera follows
    public float rotationSpeed = 10f;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletForce = 50f;
    public float fireRate = 0.2f;

    CharacterController controller;
    Vector3 velocity;
    float lastFireTime = 0f;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraPivot == null && Camera.main) cameraPivot = Camera.main.transform;
    }

    void Update()
    {
        Vector2 input = Vector2.zero;
        // Mobile input first
        if (UnityEngine.Application.isMobilePlatform)
        {
            input = MobileInput.MoveAxis;
        }
        // fallback to keyboard
        if (input == Vector2.zero)
        {
            input.x = Input.GetAxis("Horizontal");
            input.y = Input.GetAxis("Vertical");
        }

        Vector3 camForward = Vector3.Scale(Camera.main.transform.forward, new Vector3(1, 0, 1)).normalized;
        Vector3 camRight = Camera.main.transform.right;
        Vector3 move = camForward * input.y + camRight * input.x;
        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
        controller.Move(move * speed * Time.deltaTime);

        // rotate player toward movement direction smoothly
        Vector3 dir = move;
        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion target = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * rotationSpeed);
        }

        // gravity
        if (controller.isGrounded && velocity.y < 0) velocity.y = -1f;
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // firing
        bool fire = MobileInput.FirePressed || InputHelper.GetButton("Fire") || Input.GetMouseButton(0);
        if (fire && Time.time >= lastFireTime + fireRate)
        {
            lastFireTime = Time.time;
            Fire();
        }

        // bullet time input via mobile or InputHelper
        bool bullet = MobileInput.BulletTimePressed || InputHelper.GetButton("BulletTime") || Input.GetKey(KeyCode.LeftShift);
        if (bullet && BulletTimeAdvanced.Instance != null)
        {
            // The BulletTimeAdvanced handles its own input via InputHelper, but we allow explicit trigger
            // Here we simply ensure it's present; actual energy management handled by BulletTimeAdvanced.
        }
    }

    void Fire()
    {
        if (bulletPrefab && firePoint)
        {
            var b = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            var rb = b.GetComponent<Rigidbody>();
            if (rb) rb.velocity = firePoint.forward * bulletForce;
        }
    }
}
