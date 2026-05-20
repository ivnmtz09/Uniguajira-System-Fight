using UnityEngine;
using UnityEngine.SceneManagement; // Requerido para detectar los cambios de escena

public class AdministradorAudio : MonoBehaviour
{
    public static AdministradorAudio Instancia { get; private set; }

    [Header("Fuentes de Audio (Audio Sources)")]
    [Tooltip("Arrastra aquí el AudioSource que tendrá el tema del Menú")]
    public AudioSource fuenteMenu;

    [Tooltip("Arrastra aquí el AudioSource que tendrá el tema de la Batalla")]
    public AudioSource fuenteBatalla;

    private void Awake()
    {
        // ========================================================
        // 🛠️ PATRÓN SINGLETON + ANTIDESTRUCCIÓN 🛠️
        // ========================================================
        if (Instancia == null)
        {
            Instancia = this;
            DontDestroyOnLoad(gameObject); // Le ordena a Unity NO borrar este objeto al cambiar de escena
        }
        else
        {
            Destroy(gameObject); // Evita que se duplique la música si regresamos al menú
            return;
        }
    }

    private void OnEnable()
    {
        // Nos suscribimos al evento de Unity que avisa cuando una escena terminó de cargar
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private void OnDisable()
    {
        // Nos desuscribimos al apagar el script para evitar errores de memoria
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    /// <summary>
    /// Esta función se ejecuta de forma automática en el milisegundo exacto en que cambia cualquier escena
    /// </summary>
    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        string nombreEscena = escena.name;
        Debug.Log($"[Audio] Escena detectada: '{nombreEscena}'. Ajustando playlist...");

        // CASO 1: Menú de Inicio o Selección de Personajes -> Suena Track 1
        if (nombreEscena == "0_Menu_Inicio" || nombreEscena == "1_Seleccion_Personajes")
        {
            // Si la canción del menú ya estaba sonando, NO la reiniciamos (para que sea fluida)
            if (!fuenteMenu.isPlaying)
            {
                fuenteMenu.Play();
            }
            
            // Apagamos la música de pelea de inmediato
            fuenteBatalla.Stop();
        }
        
        // CASO 2: Arena de Pruebas o Pantalla de Resultados -> Suena Track 2
        else if (nombreEscena == "Arena_Pruebas" || nombreEscena == "3_Pantalla_Resultados")
        {
            // Si venimos de la arena a resultados, la música de batalla sigue de largo sin reiniciarse
            if (!fuenteBatalla.isPlaying)
            {
                fuenteBatalla.Play();
            }

            // Apagamos la música del menú de inmediato
            fuenteMenu.Stop();
        }
    }
}