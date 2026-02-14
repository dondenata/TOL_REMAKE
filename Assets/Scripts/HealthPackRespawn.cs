using UnityEngine;
using System.Collections; // Necesario para usar Corrutinas (IEnumerator)

public class HealthPackRespawn : MonoBehaviour
{
    [Header("Configuración")]
    public float healAmount = 25f;      // Cuánta vida cura
    public float respawnTime = 60f;     // Tiempo de espera (1 minuto)
    public float rotationSpeed = 100f;  // Velocidad de giro visual

    private MeshRenderer meshRenderer;  // Para ocultar el modelo
    private Collider objectCollider;    // Para que no se pueda tocar mientras reaparece
    private bool isAvailable = true;    // Control interno

    void Start()
    {
        // Obtenemos las referencias al inicio
        meshRenderer = GetComponent<MeshRenderer>();
        objectCollider = GetComponent<Collider>();
    }

    void Update()
    {
        // Solo gira si está disponible
        if (isAvailable)
        {
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isAvailable && other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponent<Health>();

            // Solo lo recogemos si al jugador le falta vida
            if (playerHealth != null && playerHealth.currentHealth < playerHealth.maxHealth)
            {
                playerHealth.Heal(healAmount);

                // En lugar de destruir, iniciamos el proceso de desaparición
                StartCoroutine(RespawnRoutine());
            }
        }
    }

    IEnumerator RespawnRoutine()
    {
        isAvailable = false;

        // "Desaparece": Desactivamos lo visual y el choque
        if (meshRenderer != null) meshRenderer.enabled = false;
        if (objectCollider != null) objectCollider.enabled = false;

        // Esperamos el tiempo definido (ej. 60 segundos)
        yield return new WaitForSeconds(respawnTime);

        // "Reaparece": Activamos todo de nuevo
        if (meshRenderer != null) meshRenderer.enabled = true;
        if (objectCollider != null) objectCollider.enabled = true;

        isAvailable = true;
    }
}