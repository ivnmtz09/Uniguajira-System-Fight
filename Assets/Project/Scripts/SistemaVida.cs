using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SistemaVida : MonoBehaviour
{
    [Header("Estadísticas")]
    public float vidaMaxima = 100f;
    private float vidaActual;

    [Header("Mecánica de Defensa (Bloqueo)")]
    public string nombreParametroBloqueo = "IsBlocking";
    [Range(0f, 1f)] public float eficienciaBloqueo = 1f;

    [Header("Interfaz de Usuario")]
    public Image barraVidaUI;

    private Animator animator;
    private bool yaMurio = false; 

    private void Start()
    {
        vidaActual = vidaMaxima;
        animator = GetComponent<Animator>();
        ActualizarHUD();
    }

    public void RecibirDano(float cantidadDano)
    {
        if (yaMurio) return; 

        if (animator != null && ParametroExiste(nombreParametroBloqueo) && animator.GetBool(nombreParametroBloqueo))
        {
            float danoAbsorbido = cantidadDano * eficienciaBloqueo;
            cantidadDano -= danoAbsorbido;
            Debug.Log($"¡{gameObject.name} BLOQUEÓ! Daño mitigado: {danoAbsorbido}. Recibido: {cantidadDano}");

            if (cantidadDano <= 0) return; 
        }

        vidaActual -= cantidadDano;
        Debug.Log(gameObject.name + " recibió " + cantidadDano + " de daño. Vida restante: " + vidaActual);

        if (animator != null && vidaActual > 0)
        {
            animator.SetTrigger("RecibirGolpe");
        }

        if (vidaActual <= 0)
        {
            vidaActual = 0;
            Morir();
        }

        ActualizarHUD();
    }

    private void ActualizarHUD()
    {
        if (barraVidaUI != null)
        {
            barraVidaUI.fillAmount = vidaActual / vidaMaxima;
        }
    }

    /// <summary>
    /// Devuelve un valor de 0f a 1f útil para que el Gestor pueda comparar quién va ganando
    /// </summary>
    public float ObtenerPorcentajeVida()
    {
        return vidaActual / vidaMaxima;
    }

    private void Morir()
    {
        yaMurio = true;
        Debug.Log($"<color=red>¡{gameObject.name} HA SIDO DERROTADO!</color>");

        if (animator != null)
        {
            animator.SetBool("EstaMuerto", true);
        }

        MonoBehaviour[] todosLosScripts = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in todosLosScripts)
        {
            if (script is Movimiento || script is IADocente || script is ControladorAtaques)
            {
                script.enabled = false; 
            }
        }

        Rigidbody rb = GetComponent<Rigidbody>();
        Collider colliderCuerpo = GetComponent<Collider>();
        StartCoroutine(SecuenciaCaidaMuerte(rb, colliderCuerpo));

        // 🔥 CONEXIÓN MAESTRA CON EL GESTOR DE COMBATE 🔥
        if (GestorCombate.Instancia != null)
        {
            GestorCombate.Instancia.NotificarKODirecto(gameObject.tag);
        }
    }

    private IEnumerator SecuenciaCaidaMuerte(Rigidbody rb, Collider colliderCuerpo)
    {
        if (rb != null)
        {
            rb.isKinematic = false; 
            rb.useGravity = true;
            rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        }

        yield return new WaitForSeconds(1.5f);

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true; 
        }

        if (colliderCuerpo != null)
        {
            colliderCuerpo.isTrigger = true;
        }
    }

    private bool ParametroExiste(string nombreParam)
    {
        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == nombreParam) return true;
        }
        return false;
    }
}