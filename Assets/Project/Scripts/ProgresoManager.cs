using UnityEngine;

public class ProgresoManager : MonoBehaviour
{
    // Instancia única (Singleton) para acceder al progreso desde cualquier escena
    public static ProgresoManager Instancia { get; private set; }

    [Header("Progreso del Jugador")]
    [Tooltip("Nivel máximo desbloqueado (1 al 6). El nivel 6 es el jefe final.")]
    public int nivelMaximoDesbloqueado = 1;

    private void Awake()
    {
        // Patrón Singleton: Asegura que solo exista un ProgresoManager en todo el juego
        if (Instancia == null)
        {
            Instancia = this;
            DontDestroyOnLoad(gameObject); // No se destruye al cambiar de escena
            CargarProgreso();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Guarda el nivel actual en la memoria del dispositivo.
    /// </summary>
    public void GuardarProgreso(int nuevoNivel)
    {
        if (nuevoNivel > nivelMaximoDesbloqueado)
        {
            nivelMaximoDesbloqueado = nuevoNivel;
            PlayerPrefs.SetInt("ProgresoNivel", nivelMaximoDesbloqueado);
            PlayerPrefs.Save();
            Debug.Log("¡Progreso Guardado! Nuevo nivel desbloqueado: " + nivelMaximoDesbloqueado);
        }
    }

    /// <summary>
    /// Carga el progreso guardado al iniciar el juego.
    /// </summary>
    private void CargarProgreso()
    {
        // Si no existe un guardado previo, por defecto inicia en el nivel 1
        nivelMaximoDesbloqueado = PlayerPrefs.GetInt("ProgresoNivel", 1);
        Debug.Log("Progreso Cargado. Nivel actual disponible: " + nivelMaximoDesbloqueado);
    }

    /// <summary>
    /// Truco de desarrollo para borrar el progreso en pruebas.
    /// </summary>
    [ContextMenu("Resetear Progreso")]
    public void ResetearProgreso()
    {
        PlayerPrefs.DeleteAll();
        nivelMaximoDesbloqueado = 1;
        Debug.Log("Progreso reseteado a Nivel 1.");
    }
}