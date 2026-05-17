using UnityEngine;
using UnityEngine.SceneManagement; // Requerido para cambiar de escenas

public class MenuManager : MonoBehaviour
{
    [Header("Configuración de Escenas")]
    [Tooltip("El nombre exacto de la escena a la que iremos al presionar Jugar")]
    [SerializeField] private string nombreSiguienteEscena = "1_Seleccion_Personaje";

    /// <summary>
    /// Función para cargar la escena del juego.
    /// </summary>
    public void EntrarAlCampus()
    {
        Debug.Log("Cargando el campus... ¡Preparate para pelear!");
        SceneManager.LoadScene(nombreSiguienteEscena);
    }

    /// <summary>
    /// Función para cerrar el juego por completo.
    /// </summary>
    public void SalirDelJuego()
    {
        Debug.Log("El jugador ha cerrado el software.");
        
        // Cierra la aplicación (Solo funciona en el juego ya compilado/exportado .exe)
        Application.Quit();

        // Este truco nos permite ver en la consola del editor que el botón funciona
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}