using UnityEngine;

public class Enemy_Combate : MonoBehaviour
{
    public int damage = 1;
    public Transform attackPoint;
    public float weaponRange = 1f;
    public LayerMask playerLayer;

    [Header("Knockback")]
    public float KnockbackForce = 8f;
    public float StunTime = 0.25f;

    [Header("Obstáculos que bloquean ataques (suelo, muro, boundaries, etc.)")]
    public LayerMask obstacleMask;

    private bool canDamage = true;

    public void Attack()
    {
        if (!canDamage) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, weaponRange, playerLayer);
        foreach (var h in hits)
        {
            // Obstáculo entre ambos -> no golpea
            if (Physics2D.Linecast(attackPoint.position, h.transform.position, obstacleMask))
                continue;

            // 1) Aplica KNOCKBACK primero (si el jugador muere al recibir daño, ya no habrá corrutinas)
            var pm = h.GetComponent<PlayerMovement>();
            if (pm != null)
                pm.Knockback(transform, KnockbackForce, StunTime);

            // 2) Ahora sí aplica el daño
            var ph = h.GetComponent<PlayerHealth>();
            if (ph != null)
                ph.ChangeHealth(-damage);
        }

        StartCoroutine(AttackCooldown());
    }

    private System.Collections.IEnumerator AttackCooldown()
    {
        canDamage = false;
        yield return new WaitForSeconds(0.5f);
        canDamage = true;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(attackPoint.position, weaponRange);
    }
}
