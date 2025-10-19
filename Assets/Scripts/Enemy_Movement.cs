using UnityEngine;

public class Enemy_Movement : MonoBehaviour
{
    [Header("Movimiento / Persecución")]
    public float speed = 3f;
    public float attackRange = 2f;
    public float attackCooldown = 2f;
    public float playerDetectRange = 5f;

    [Tooltip("Transform desde donde se hace la detección radial del jugador.")]
    public Transform detectionPoint;
    public LayerMask playerLayer;

    [Header("Confinamiento")]
    [Tooltip("Zona en la que puede moverse el enemigo. Usa Polygon/Box/Composite Collider 2D (recomendado isTrigger = true).")]
    public Collider2D movementZone;

    [Header("Ataque (control de cancelación)")]
    [Tooltip("Tiempo durante el cual NO se cancela el ataque aunque el jugador salga del rango (windup + primeros frames).")]
    public float attackStickTime = 0.35f;

    private float attackCooldownTimer;
    private float attackLockTimer; // mientras > 0, no se cancela el ataque
    private int facingDirection = -1;
    private EnemyState enemyState;

    private Rigidbody2D rb;
    private Transform player;
    private Animator anim;

    private Vector2 desiredVelocity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        ChangeState(EnemyState.Idle);
    }

    void Update()
    {
        if (enemyState != EnemyState.Knockback) // ✅ nombre unificado
        {
            CheckForPlayer();

            if (attackCooldownTimer > 0f) attackCooldownTimer -= Time.deltaTime;
            if (attackLockTimer > 0f) attackLockTimer -= Time.deltaTime;

            if (enemyState == EnemyState.Chasing)
                desiredVelocity = ComputeChaseVelocity();
            else
                desiredVelocity = Vector2.zero; // Idle o Attacking
        }
    }

    void FixedUpdate()
    {
        if (movementZone != null)
        {
            Vector2 nextPos = rb.position + desiredVelocity * Time.fixedDeltaTime;
            if (!movementZone.OverlapPoint(nextPos))
            {
                rb.linearVelocity = Vector2.zero; // ✅
                return;
            }
        }

        rb.linearVelocity = desiredVelocity; // ✅
    }

    private Vector2 ComputeChaseVelocity()
    {
        if (player == null) return Vector2.zero;

        if (movementZone != null)
        {
            bool enemyInside = movementZone.OverlapPoint(transform.position);
            bool playerInside = movementZone.OverlapPoint(player.position);

            if (!enemyInside)
            {
                Vector2 dirBack = ((Vector2)movementZone.bounds.center - rb.position).normalized;
                return dirBack * speed;
            }
            if (!playerInside) return Vector2.zero;
        }

        if ((player.position.x > transform.position.x && facingDirection == -1) ||
            (player.position.x < transform.position.x && facingDirection == 1))
            Flip();

        Vector2 direction = ((Vector2)player.position - rb.position).normalized;
        return direction * speed;
    }

    void Flip()
    {
        facingDirection *= -1;
        var s = transform.localScale; s.x *= -1f; transform.localScale = s;
    }

    private void CheckForPlayer()
    {
        if (attackLockTimer > 0f)
        {
            Vector2 originL = detectionPoint ? (Vector2)detectionPoint.position : (Vector2)transform.position;
            var hitsL = Physics2D.OverlapCircleAll(originL, playerDetectRange, playerLayer);
            if (hitsL.Length > 0) player = hitsL[0].transform;
            return;
        }

        Vector2 origin = detectionPoint ? (Vector2)detectionPoint.position : (Vector2)transform.position;
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, playerDetectRange, playerLayer);

        if (hits.Length > 0)
        {
            player = hits[0].transform;
            float dist = Vector2.Distance(transform.position, player.position);

            if (dist <= attackRange && attackCooldownTimer <= 0f)
            {
                attackCooldownTimer = attackCooldown;
                attackLockTimer = attackStickTime;
                ChangeState(EnemyState.Attacking);
            }
            else if (dist > attackRange)
            {
                ChangeState(EnemyState.Chasing);
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero; // ✅
            ChangeState(EnemyState.Idle);
        }
    }

    public void ChangeState(EnemyState newState)
    {
        if (enemyState == newState) return;

        if (enemyState == EnemyState.Idle) anim.SetBool("isIdle", false);
        else if (enemyState == EnemyState.Chasing) anim.SetBool("isChasing", false);
        else if (enemyState == EnemyState.Attacking) anim.SetBool("isAttacking", false);

        enemyState = newState;

        if (enemyState == EnemyState.Idle) anim.SetBool("isIdle", true);
        else if (enemyState == EnemyState.Chasing) anim.SetBool("isChasing", true);
        else if (enemyState == EnemyState.Attacking) anim.SetBool("isAttacking", true);
        // Si quieres animación de knockback, añade un flag aquí
    }
}

public enum EnemyState
{
    Idle,
    Chasing,
    Attacking,
    Knockback // ✅ nombre unificado
}
