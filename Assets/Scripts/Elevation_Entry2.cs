using UnityEngine;

public class Elevation_Entry2 : MonoBehaviour
{
    public Collider2D[] mountainColliders;
    public Collider2D[] boundaryColliders;

    [Header("Visual")]
    public int sortingOrderOnEnter = 39;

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

        // Ignorar colisiones Player ↔ Boundary
        if (playerLayer >= 0 && boundaryLayer >= 0)
            Physics2D.IgnoreLayerCollision(playerLayer, boundaryLayer, true);

        // Mantén tu comportamiento original
        foreach (Collider2D mountain in mountainColliders)
            if (mountain != null) mountain.enabled = false;

        foreach (Collider2D boundary in boundaryColliders)
            if (boundary != null) boundary.enabled = true;

        var sr = collision.GetComponent<SpriteRenderer>();
        if (sr != null) sr.sortingOrder = sortingOrderOnEnter;
    }
}
