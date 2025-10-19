using UnityEngine;

public class Player_Combat : MonoBehaviour
{
    public Transform attackPoint;
    public float weaponRange = 1f;
    public float knockbackForce = 50f;
    public float knockbackTime = 0.15f;
    public float stunTime = 0.3f;
    public LayerMask enemyLayer;
    public int damage = 1;

    public Animator anim;

    public float cooldown = 2f;
    private float timer;

    void Update()
    {
        if (timer > 0f) timer -= Time.deltaTime;
    }

    public void Attack()
    {
        if (timer > 0f) return;
        if (anim) anim.SetBool("isAttacking", true);
        timer = cooldown;
    }

    // Llamado por Animation Event en el frame del golpe
    public void DealDamage()
    {
        if (attackPoint == null)
        {
            Debug.LogError("Player_Combat: 'attackPoint' no asignado.", this);
            return;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, weaponRange, enemyLayer);
        if (hits == null || hits.Length == 0) return;

        foreach (var h in hits)
        {
            if (h == null) continue;

            // Buscar componentes tanto en el objeto como en el padre
            var hp = h.GetComponent<Enemy_Health>() ?? h.GetComponentInParent<Enemy_Health>();
            var kb = h.GetComponent<Enemy_Knockback>() ?? h.GetComponentInParent<Enemy_Knockback>();

            if (hp != null) hp.ChangeHealth(-damage);
            if (kb != null) kb.Knockback(transform, knockbackForce, knockbackTime, stunTime);
        }
    }

    public void FinishAttacking()
    {
        if (anim) anim.SetBool("isAttacking", false);
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, weaponRange);
    }
}
