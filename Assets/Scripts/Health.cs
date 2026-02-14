using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using StarterAssets;

public class Health : MonoBehaviour
{
    // Creamos las opciones para el menú desplegable
    public enum SpawnMode { MasCercano, Aleatorio }

    [Header("Estadísticas")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Referencias UI")]
    public Slider healthBar;
    public TextMeshProUGUI healthText;

    [Header("Feedback Visual")]
    public Image damageOverlay;
    public float flashSpeed = 5f;
    public Color flashColor = new Color(1f, 0f, 0f, 0.3f);
    public float criticalThreshold = 20f;
    public float pulseSpeed = 2f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip heartbeatSound;
    [Range(0f, 1f)] public float heartbeatVolume = 0.5f;

    [Header("Muerte y Multi-Respawn")]
    public SpawnMode modoDeRespawn = SpawnMode.MasCercano; // Selector en el inspector
    public List<Transform> respawnPoints;
    public string deathTrigger = "Die";
    public float timeToRespawn = 4.0f;

    private bool damaged;
    private bool isDead = false;
    private Animator anim;

    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        if (damageOverlay != null) damageOverlay.color = Color.clear;
        UpdateUI();
    }

    void Update()
    {
        if (isDead) return;
        ManejarVisualesYAudio();
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;
        damaged = true;
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateUI();
        if (currentHealth <= 0) Die();
    }

    public void Heal(float amount)
    {
        if (isDead) return;
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateUI();
    }

    void UpdateUI()
    {
        if (healthBar != null) healthBar.value = currentHealth / maxHealth;
        if (healthText != null)
            healthText.text = Mathf.RoundToInt(currentHealth) + " / " + maxHealth;
    }

    void ManejarVisualesYAudio()
    {
        if (damageOverlay == null) return;
        if (damaged)
        {
            damageOverlay.color = flashColor;
            damaged = false;
        }
        else if (currentHealth <= criticalThreshold && currentHealth > 0)
        {
            float alphaSin = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;
            damageOverlay.color = new Color(flashColor.r, flashColor.g, flashColor.b, alphaSin * 0.25f);
            if (audioSource != null && heartbeatSound != null && !audioSource.isPlaying)
            {
                audioSource.clip = heartbeatSound;
                audioSource.loop = true;
                audioSource.volume = heartbeatVolume;
                audioSource.Play();
            }
        }
        else
        {
            damageOverlay.color = Color.Lerp(damageOverlay.color, Color.clear, flashSpeed * Time.deltaTime);
            if (audioSource != null && audioSource.isPlaying && audioSource.clip == heartbeatSound)
                audioSource.Stop();
        }
    }

    void Die()
    {
        isDead = true;
        if (anim != null)
        {
            anim.SetBool("EstaMuerto", true);
            anim.SetTrigger(deathTrigger);
        }

        ThirdPersonController controller = GetComponent<ThirdPersonController>();
        if (controller != null) controller.enabled = false;

        StarterAssetsInputs inputs = GetComponent<StarterAssetsInputs>();
        if (inputs != null) inputs.enabled = false;

        if (audioSource != null) audioSource.Stop();
        StartCoroutine(RespawnRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(timeToRespawn);

        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // Lógica de selección según el modo elegido en el inspector
        Transform puntoElegido = null;

        if (modoDeRespawn == SpawnMode.MasCercano)
        {
            puntoElegido = GetClosestRespawnPoint();
        }
        else
        {
            puntoElegido = GetRandomRespawnPoint();
        }

        if (puntoElegido != null)
        {
            transform.position = puntoElegido.position;
            transform.rotation = puntoElegido.rotation;
        }

        if (cc != null) cc.enabled = true;

        currentHealth = maxHealth;
        isDead = false;

        if (anim != null)
        {
            anim.SetBool("EstaMuerto", false);
            anim.Rebind();
        }

        ThirdPersonController controller = GetComponent<ThirdPersonController>();
        if (controller != null) controller.enabled = true;

        StarterAssetsInputs inputs = GetComponent<StarterAssetsInputs>();
        if (inputs != null) inputs.enabled = true;

        UpdateUI();
    }

    Transform GetClosestRespawnPoint()
    {
        if (respawnPoints.Count == 0) return null;
        Transform closest = null;
        float minDistance = Mathf.Infinity;
        Vector3 currentPos = transform.position;

        foreach (Transform t in respawnPoints)
        {
            if (t == null) continue;
            float dist = Vector3.Distance(t.position, currentPos);
            if (dist < minDistance)
            {
                closest = t;
                minDistance = dist;
            }
        }
        return closest;
    }

    Transform GetRandomRespawnPoint()
    {
        if (respawnPoints.Count == 0) return null;
        int randomIndex = Random.Range(0, respawnPoints.Count);
        return respawnPoints[randomIndex];
    }
}