using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth;

    [Header("UI")]
    public TMP_Text healthText;        // arrastra tu “HP Text” aquí
    public Animator healthTextAnim;    // opcional (solo si tienes animación)

    private void Start()
    {
        // Si no se configuró la vida actual, empieza al máximo
        if (currentHealth <= 0)
            currentHealth = maxHealth;

        UpdateHealthUI();
    }

    public void ChangeHealth(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth); // no dejar valores negativos o mayores

        // Si hay animación, ejecútala
        if (healthTextAnim != null)
            healthTextAnim.Play("TextUpdate");

        UpdateHealthUI();

        // Si la vida llega a 0, desactiva al jugador
        if (currentHealth <= 0)
        {
            Debug.Log("Jugador derrotado");
            gameObject.SetActive(false);
        }
    }

    private void UpdateHealthUI()
    {
        if (healthText != null)
            healthText.text = $"HP: {currentHealth} / {maxHealth}";
    }
}