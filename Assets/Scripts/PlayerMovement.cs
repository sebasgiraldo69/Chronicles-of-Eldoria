using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float dead = 0.1f;
    [SerializeField] private bool flipWithSpriteRenderer = true;

    [Header("Knockback")]
    [Tooltip("Multiplicador para atenuar el impulso durante el stun (0-1).")]
    [Range(0f, 1f)] public float knockbackDamping = 0.9f;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    private Vector2 movement;
    private int facingDirection = 1;
    private bool isKnockedBack;

    public Player_Combat player_Combat;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        if (flipWithSpriteRenderer)
            sr = GetComponentInChildren<SpriteRenderer>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    private void Update()
    {
        // --- Input de ataque (puedes seguir usando el viejo Input Manager si lo tienes configurado)
        if (Input.GetButtonDown("Slash"))
        {
            if (player_Combat != null)
                player_Combat.Attack();
        }

        // --- Actualizaci�n de anim y facing en base al movimiento
        Vector2 m = movement;
        if (Mathf.Abs(m.x) < dead) m.x = 0f;
        if (Mathf.Abs(m.y) < dead) m.y = 0f;

        anim.SetFloat("Horizontal", m.x);
        anim.SetFloat("Vertical", m.y);

        if (m.x > dead) facingDirection = 1;
        else if (m.x < -dead) facingDirection = -1;

        if (flipWithSpriteRenderer && sr != null)
            sr.flipX = (facingDirection == -1);
        else
        {
            Vector3 s = transform.localScale;
            s.x = Mathf.Abs(s.x) * facingDirection;
            transform.localScale = s;
        }
    }

    private void FixedUpdate()
    {
        if (isKnockedBack) return;

        Vector2 vel = movement;
        if (vel.sqrMagnitude > 1f) vel.Normalize();
        rb.linearVelocity = vel * speed;     // <-- corregido
    }

    // Nuevo Input System (InputAction "Move")
    public void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }

    public int FacingDirection => facingDirection;

    public void Knockback(Transform enemy, float force, float stunTime)
    {
        if (force <= 0f || stunTime <= 0f) return;

        StopAllCoroutines();
        isKnockedBack = true;
        movement = Vector2.zero;

        Vector2 dir = ((Vector2)transform.position - (Vector2)enemy.position).normalized;

        rb.linearVelocity = Vector2.zero;    // <-- corregido
        rb.AddForce(dir * force, ForceMode2D.Impulse);

        StartCoroutine(KnockbackRoutine(stunTime));
    }

    private IEnumerator KnockbackRoutine(float stunTime)
    {
        float t = 0f;
        while (t < stunTime)
        {
            rb.linearVelocity *= knockbackDamping;   // <-- corregido
            t += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        rb.linearVelocity = Vector2.zero;    // <-- corregido
        isKnockedBack = false;
    }
}
