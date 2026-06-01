using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    public enum EnemyType { Assaulter, Tank }

    [Header("Tipo de enemigo")]
    public EnemyType enemyType = EnemyType.Assaulter;

    [Header("Movimiento")]
    public float moveSpeed = 1.5f;
    public float detectionRange = 12f;
    public float attackRange = 1.5f;

    [Header("Ataque")]
    public int attackDamage = 10;
    public float attackCooldown = 3f;
    private float attackTimer = 3f;

    [Header("Objetivo")]
    public Transform target;
    public Transform generatorTarget;

    private Rigidbody2D rb;
    private Enemy1Animator anim1;
    private Enemy2Animator anim2;
    private EnemyHealth health;
    private bool hasScreamed = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.mass = 100f;
        anim1  = GetComponent<Enemy1Animator>();
        anim2  = GetComponent<Enemy2Animator>();
        health = GetComponent<EnemyHealth>();
    }

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
            Collider2D myCol = GetComponent<Collider2D>();
            Collider2D playerCol = player.GetComponent<Collider2D>();
            if (myCol != null && playerCol != null)
                Physics2D.IgnoreCollision(myCol, playerCol);
        }

        GameObject core = GameObject.Find("NuclearCore");
        if (core != null && generatorTarget == null)
            generatorTarget = core.transform;

        if (enemyType == EnemyType.Tank)
        {
            moveSpeed     *= 0.55f;
            attackDamage   = Mathf.RoundToInt(attackDamage * 2.5f);
            attackCooldown *= 1.8f;
        }
    }

    void Update()
    {
        if (generatorTarget == null && target == null) return;

        attackTimer -= Time.deltaTime;

        float distToPlayer = target != null ?
            Vector2.Distance(transform.position, target.position) : 999f;

        float distToCore = generatorTarget != null ?
            Vector2.Distance(transform.position, generatorTarget.position) : 999f;

        if (distToPlayer <= detectionRange && !hasScreamed)
        {
            hasScreamed = true;
            if (Random.value < 0.5f)
                anim1?.TriggerScream();
        }

        // Jugador tiene prioridad solo si esta mas cerca que el nucleo
        if (target != null && distToPlayer <= detectionRange && distToPlayer <= distToCore)
        {
            if (distToPlayer > attackRange)
                MoveTowards(target.position);
            else
                AttackPlayer(target.GetComponent<PlayerHealth>());
        }
        else if (generatorTarget != null)
        {
            if (distToCore > attackRange)
                MoveTowards(generatorTarget.position);
            else
            {
                rb.linearVelocity = Vector2.zero;
                if (attackTimer <= 0)
                {
                    NuclearCore core = generatorTarget.GetComponent<NuclearCore>();
                    core?.TakeDamage(attackDamage);
                    anim1?.TriggerAttack();
                    anim2?.TriggerAttack();
                    attackTimer = attackCooldown;
                }
            }
        }
    }

    void MoveTowards(Vector3 targetPos)
    {
        Vector2 dir = (targetPos - transform.position).normalized;
        rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);
    }

    void AttackPlayer(PlayerHealth playerHealth)
    {
        rb.linearVelocity = Vector2.zero;
        if (attackTimer > 0) return;

        anim1?.TriggerAttack();
        anim2?.TriggerAttack();

        playerHealth?.TakeDamage(attackDamage, transform);
        attackTimer = attackCooldown;
    }

    public void OnHurt()
    {
        anim1?.TriggerHurt();
        anim2?.TriggerHurt();
    }

    public void OnDead()
    {
        anim1?.TriggerDead();
        anim2?.TriggerDead();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}