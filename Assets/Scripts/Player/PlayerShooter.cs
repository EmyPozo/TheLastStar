using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    [Header("Disparo")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 20f;
    public float fireRate = 0.2f;

    [Header("Weapon Spread")]
    public float spreadMin = 0f;
    public float spreadMax = 12f;
    public float spreadIncreaseRate = 8f;
    public float spreadRecoveryRate = 15f;

    [Header("Granada")]
    public GameObject grenadePrefab;
    public float grenadeForce = 5f;
    public float grenadeCooldown = 3f;
    private float grenadeTimer = 0f;

    [Header("Audio")]
    public AudioClip shootSFX;
    public AudioClip grenadeSFX;

    private float currentSpread = 0f;
    private float nextFireTime = 0f;
    private Camera mainCam;
    private AudioSource audioSource;
    private SpriteRenderer sr;
    private bool isShooting = false;
    private PlayerAnimator playerAnimator;

    public bool IsShooting => isShooting;

    void Awake()
    {
        mainCam = Camera.main;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        sr = GetComponentInChildren<SpriteRenderer>();
        playerAnimator = GetComponent<PlayerAnimator>();
    }

    void Update()
    {
        AimWeapon();

        grenadeTimer -= Time.deltaTime;
        isShooting = Input.GetMouseButton(0);

        if (isShooting && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }

        if (!isShooting)
            currentSpread = Mathf.MoveTowards(currentSpread, spreadMin, spreadRecoveryRate * Time.deltaTime);

        // Granada con tecla G hacia el cursor
        if (Input.GetKeyDown(KeyCode.G) && grenadeTimer <= 0f)
        {
            ThrowGrenade();
            grenadeTimer = grenadeCooldown;
            playerAnimator?.TriggerGrenade();
        }
    }

    void AimWeapon()
    {
        if (firePoint == null || mainCam == null) return;

        Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0;
        Vector2 direction = (mouseWorld - firePoint.position).normalized;

        if (sr != null)
        {
            if (direction.x < 0) sr.flipX = true;
            else sr.flipX = false;
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        firePoint.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        float spreadAngle = Random.Range(-currentSpread, currentSpread);
        Quaternion spreadRotation = Quaternion.Euler(0, 0, spreadAngle) * firePoint.rotation;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, spreadRotation);
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        if (bulletRb != null)
            bulletRb.linearVelocity = spreadRotation * Vector2.right * bulletSpeed;

        currentSpread = Mathf.Clamp(currentSpread + spreadIncreaseRate * Time.deltaTime, spreadMin, spreadMax);

        if (shootSFX != null)
            audioSource.PlayOneShot(shootSFX, 0.6f);
    }

    void ThrowGrenade()
    {
        if (grenadePrefab == null || firePoint == null) return;

        // Instanciar desde la mano del jugador
        GameObject grenade = Instantiate(grenadePrefab, firePoint.position, Quaternion.identity);
        Rigidbody2D grenadeRb = grenade.GetComponent<Rigidbody2D>();

        if (grenadeRb != null)
        {
            // Direccion hacia el cursor con arco natural
            Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = 0;
            Vector2 throwDir = (mouseWorld - firePoint.position).normalized;
            // Agregar componente vertical para arco
            throwDir.y = Mathf.Abs(throwDir.y) + 0.3f;
            throwDir = throwDir.normalized;
            grenadeRb.linearVelocity = throwDir * grenadeForce;
        }

        if (grenadeSFX != null)
            audioSource.PlayOneShot(grenadeSFX, 0.8f);
    }
}
