using UnityEngine;

public class Elevation_Entry : MonoBehaviour
{
    public Collider2D[] mountainColliders;
    public Collider2D[] boundaryColliders;

    [Header("Visual")]
    public int sortingOrderOnEnter = 20;

    [Header("Layers (deben existir en Project Settings > Tags & Layers)")]
    public string playerLayerName = "Player";
    public string boundaryLayerName = "Boundary";

    private int playerLayer;
    private int boundaryLayer;

    private void Awake()
    {
        playerLayer = LayerMask.NameToLayer(playerLayerName);
        boundaryLayer = LayerMask.NameToLayer(boundaryLayerName);

        if (playerLayer == -1)
            Debug.LogWarning($"[Elevation_Entry] Layer '{playerLayerName}' no existe.");
        if (boundaryLayer == -1)
            Debug.LogWarning($"[Elevation_Entry] Layer '{boundaryLayerName}' no existe.");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        // 🔹 Evita tocar colliders: solo ignora la colisión del Player con los boundaries
        if (playerLayer >= 0 && boundaryLayer >= 0)
            Physics2D.IgnoreLayerCollision(playerLayer, boundaryLayer, true);

        // 🔹 Mantén compatibilidad con tu lógica original por si la usas en montañas
        foreach (Collider2D mountain in mountainColliders)
            if (mountain != null) mountain.enabled = false;

        foreach (Collider2D boundary in boundaryColliders)
            if (boundary != null) boundary.enabled = true;

        // 🔹 Cambia el orden visual del sprite
        var sr = collision.GetComponent<SpriteRenderer>();
        if (sr != null) sr.sortingOrder = sortingOrderOnEnter;
    }
}
