using UnityEngine;

public class AkeytsuFixer : MonoBehaviour
{
    public GameObject akeytsuModel; // Arrastra aquí tu modelo de Akeytsu (el hijo)
    private Animator mainAnimator;

    void Start()
    {
        mainAnimator = GetComponent<Animator>();
        FixCharacter();
    }

    [ContextMenu("Fix Now")] // Esto permite ejecutarlo desde el Inspector haciendo clic derecho
    public void FixCharacter()
    {
        if (akeytsuModel == null || mainAnimator == null) return;

        // 1. Obtenemos el Avatar del hijo (el de Akeytsu)
        Animator childAnimator = akeytsuModel.GetComponent<Animator>();
        if (childAnimator != null && childAnimator.avatar != null)
        {
            // 2. Se lo asignamos al padre
            mainAnimator.avatar = childAnimator.avatar;

            // 3. Desactivamos el animator del hijo para que no haya conflicto
            childAnimator.enabled = false;
        }

        // 4. Forzamos a Unity a re-escanear los huesos del hijo
        mainAnimator.Rebind();
        mainAnimator.Update(0f);

        Debug.Log("Avatar de Akeytsu vinculado y Rebind ejecutado");
    }
}