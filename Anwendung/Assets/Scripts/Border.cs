using UnityEngine;

public class Border : MonoBehaviour
{
    [Header("Referenzen")]
    public Transform playerRig;         // XR Origin oder Player Capsule
    public Transform safeZoneCenter;    // Mittelpunkt / Nullpunkt
    public Renderer warningObject;      // Objekt für Warnfarbe

    [Header("Einstellungen")]
    public float fadeDuration = 0.2f;   // Zeit bis Teleport
    public float teleportOffset = 5f; // Abstand innerhalb der Box nach Teleport

    private BoxCollider boxCollider;
    private Material matInstance;
    private Color baseColor;
    private float timer = 0f;
    private bool playerOutside = false;

    void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
        if (!boxCollider || !boxCollider.isTrigger)
            Debug.LogWarning("Bitte BoxCollider als Trigger setzen!");

        if (warningObject)
        {
            matInstance = warningObject.material;
            baseColor = matInstance.color;
            baseColor.a = 0f;
            matInstance.color = baseColor;
        }
    }

    void Update()
    {
        // Spielerposition relativ zum Collider
        bool inside = boxCollider.bounds.Contains(playerRig.position);

        if (!inside)
        {
            if (!playerOutside)
            {
                playerOutside = true;
                timer = 0f;
            }

            timer += Time.deltaTime;

            // Alpha-Fade
            if (matInstance)
            {
                Color c = baseColor;
                c.a = Mathf.Clamp01(timer / fadeDuration);
                matInstance.color = c;
            }

            if (timer >= fadeDuration)
            {
                TeleportPlayerInside();
                ResetWarning();
            }
        }
        else
        {
            ResetWarning();
        }
    }

    private void ResetWarning()
    {
        if (playerOutside) {
            playerOutside = false;
            timer = 0f;
            if (matInstance)
            {
                Color c = baseColor;
                c.a = 0f;
                matInstance.color = c;
            }
        }
    }

    private void TeleportPlayerInside()
    {
        // Spieler Richtung Mittelpunkt bewegen, bis er wieder in der Box ist
        Vector3 dir = (safeZoneCenter.position - playerRig.position).normalized;

        // Solange nach innen verschieben, bis er in den Bounds ist
        Vector3 newPos = playerRig.position;
        int safetyCounter = 0;
        while (!boxCollider.bounds.Contains(newPos) && safetyCounter < 20)
        {
            newPos += dir * teleportOffset;
            safetyCounter++;
        }

        playerRig.position = newPos;
    }
}
