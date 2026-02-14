using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class CharacterSelector : MonoBehaviour
{
    [Header("Configuración de Avatares")]
    public List<GameObject> avatars;

    [Header("Controles")]
    public string switchKeyName = "f1";

    private int currentIndex = 0;
    private Animator mainAnimator;

    void Start()
    {
        mainAnimator = GetComponent<Animator>();
        // Aseguramos que el Animator esté en modo "siempre animar" para evitar congelamientos
        mainAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        InitializeAvatars();
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        var key = keyboard[switchKeyName] as KeyControl;
        if (key != null && key.wasPressedThisFrame)
        {
            SwitchCharacter();
        }
    }

    void InitializeAvatars()
    {
        if (avatars.Count == 0) return;
        for (int i = 0; i < avatars.Count; i++)
        {
            if (avatars[i] != null)
                avatars[i].SetActive(i == currentIndex);
        }
        UpdateAnimator();
    }

    public void SwitchCharacter()
    {
        if (avatars.Count < 2) return;

        avatars[currentIndex].SetActive(false);
        currentIndex = (currentIndex + 1) % avatars.Count;
        avatars[currentIndex].SetActive(true);

        UpdateAnimator();
    }

    void UpdateAnimator()
    {
        if (avatars[currentIndex] == null || mainAnimator == null) return;

        Animator childAnimator = avatars[currentIndex].GetComponent<Animator>();

        if (childAnimator != null)
        {
            // 1. Cambiamos el Avatar
            mainAnimator.avatar = childAnimator.avatar;

            // 2. FORZAMOS EL REBIND
            mainAnimator.Rebind();

            // 3. FIX PARA EL HUNDIMIENTO Y CONGELACIÓN:
            // Sincronizamos la posición local para que no herede offsets raros
            avatars[currentIndex].transform.localPosition = Vector3.zero;
            avatars[currentIndex].transform.localRotation = Quaternion.identity;

            // 4. Desactivamos el animator del hijo para que no interfiera
            childAnimator.enabled = false;
        }
    }
}