using UnityEngine;
using UnityEngine.SceneManagement; // Requerido para cambiar de escenas
using UnityEngine.EventSystems;   // Requerido para controlar el teclado/foco
using System.Collections;         // Requerido para usar Corrutinas

public class MenuManager : MonoBehaviour
{
    [Header("Configuración de Escenas")]
    [Tooltip("El nombre exacto de la escena a la que iremos al presionar Jugar")]
    [SerializeField] private string nombreSiguienteEscena = "1_Seleccion_Personajes";

    [Header("Navegación con Teclado")]
    [Tooltip("Arrastra aquí el primer botón del menú (Ej: Btn_Jugar) para que se auto-enfoque")]
    [SerializeField] private GameObject botonPrimerEnfoque;

    private void Start()
    {
        StartCoroutine(EnfocarBotonAlIniciar());

        // ========================================================
        // 🔍 ESCÁNER DE DIAGNÓSTICO SENIOR (Para matar el bug) 🔍
        // ========================================================
        int conteoEscenas = SceneManager.sceneCountInBuildSettings;
        Debug.Log($"<color=cyan>[Diagnóstico] Unity dice que hay {conteoEscenas} escenas cargadas en el perfil actual.</color>");
        
        for (int i = 0; i < conteoEscenas; i++)
        {
            // Extrae el nombre limpio de la escena sin la ruta completa
            string nombreLimpio = System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
            Debug.Log($"-> Escena permitida por el juego [{i}]: '{nombreLimpio}'");
        }
    }

    private IEnumerator EnfocarBotonAlIniciar()
    {
        yield return null;

        if (botonPrimerEnfoque != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null); 
            EventSystem.current.SetSelectedGameObject(botonPrimerEnfoque); 
        }
    }

    public void EntrarAlCampus()
    {
        Debug.Log("Cargando el campus... ¡Preparate para pelear!");
        SceneManager.LoadScene(nombreSiguienteEscena);
    }

    public void SalirDelJuego()
    {
        Debug.Log("El jugador ha cerrado el software.");
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}