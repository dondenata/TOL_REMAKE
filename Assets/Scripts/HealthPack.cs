using UnityEngine;

public class HealthPack : MonoBehaviour
{
    public float healAmount = 25f; // Cuánta vida recupera
    public float rotationSpeed = 100f; // Para que el botiquín gire y se vea mejor

    void Update()
    {
        // Un toque visual: que el botiquín flote o gire
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Buscamos si el objeto que entró tiene el script de salud
        Health playerHealth = other.GetComponent<Health>();

        if (playerHealth != null)
        {
            // Solo lo curamos si le falta vida
            if (playerHealth.currentHealth < playerHealth.maxHealth)
            {
                playerHealth.Heal(healAmount);

                // Destruimos el botiquín para que no se pueda usar infinitamente
                Destroy(gameObject);
            }
        }
    }
}