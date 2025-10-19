using UnityEngine;

public class Elevation_Exit : MonoBehaviour
{
    public Collider2D[] mountainColliders;
    public Collider2D[] boundaryColliders;

    [Header("Visual")]
    public int sortingOrderOnExit = 10;

    [Header("Layers (deben existir en Project Settings > Tags & Layers)")]
    public string playerLayerName = "Player";
    public string boundaryLayerName = "Boundary";

    private int playerLayer;
    private int boundaryLayer;

    private void Awake()
    {
        playerLayer = LayerMask.NameToLayer(playerLayerName);
        boundaryLayer = LayerMask.NameToLayer(boundaryLayerName);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        // 🔹 Restaurar colisiones Player ↔ Boundary
        if (playerLayer >= 0 && boundaryLayer >= 0)
            Physics2D.IgnoreLayerCollision(playerLayer, boundaryLayer, false);

        // 🔹 Mantén compatibilidad con tu lógica original
        foreach (Collider2D mountain in mountainColliders)
            if (mountain != null) mountain.enabled = true;

        foreach (Collider2D boundary in boundaryColliders)
            if (boundary != null) boundary.enabled = false;

        // 🔹 Cambia sorting del jugador
        var sr = collision.GetComponent<SpriteRenderer>();
        if (sr != null) sr.sortingOrder = sortingOrderOnExit;
    }
}
