using UnityEngine;

public class TakeDamage : MonoBehaviour
{
    [Header("Configuración de Daño")]
    public float damageAmount = 10f; // Cuánto daño quita
    public float damageCooldown = 1.0f; // Tiempo entre golpes (segundos)

    private float nextDamageTime; // Para controlar el reloj interno

    // Este método funciona si el objeto NO es "Trigger" (tiene colisión física)
    private void OnCollisionStay(Collision collision)
    {
        // 1. Verificamos si es el jugador por su Tag
        if (collision.gameObject.CompareTag("Player"))
        {
            // 2. Intentamos obtener su componente de Salud
            Health playerHealth = collision.gameObject.GetComponent<Health>();

            // 3. Si tiene salud y ya pasó el tiempo de espera... ¡PUM!
            if (playerHealth != null && Time.time >= nextDamageTime)
            {
                playerHealth.TakeDamage(damageAmount);

                // Programamos el siguiente golpe
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }

    // OPCIONAL: Si tu objeto es un "Trigger" (transparente), usa este también:
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponent<Health>();
            if (playerHealth != null && Time.time >= nextDamageTime)
            {
                playerHealth.TakeDamage(damageAmount);
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }
}