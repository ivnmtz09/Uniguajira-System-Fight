using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems; // Obligatorio para controlar el teclado
using System.Collections;

public class ControladorResultados : MonoBehaviour
{
    [Header("Referencias de UI (Los objetos hijos)")]
    [Tooltip("Arrastra aquí el objeto TextMeshPro que dice VICTORIA")]
    public GameObject objetoVictoria;

    [Tooltip("Arrastra aquí el objeto TextMeshPro que dice DERROTA")]
    public GameObject objetoDerrota;

    [Header("Navegación con Teclado")]
    [Tooltip("Arrastra aquí el primer botón (Ej: Botón de Revancha) para que se ilumine solo")]
    public GameObject botonPrimerEnfoque;

    [Header("Configuración de Rutas de Escenas (¡Ya Corregidas!)")]
    private string escenaPelea = "Arena_Pruebas"; 
    private string escenaSeleccion = "1_Seleccion_Personajes"; 
    private string escenaMenu = "0_Menu_Inicio"; 

    private void Start()
    {
        // 1. Apagar letreros de base
        if (objetoVictoria != null) objetoVictoria.SetActive(false);
        if (objetoDerrota != null) objetoDerrota.SetActive(false);

        // 2. Leer quién ganó la batalla desde la memoria del juego
        string ganador = PlayerPrefs.GetString("Ganador", "Estudiante");

        Debug.Log($"[Resultados] El ganador en el registro de PlayerPrefs es: {ganador}");

        // 3. Encender el letrero correspondiente
        if (ganador == "Estudiante")
        {
            if (objetoVictoria != null) objetoVictoria.SetActive(true);
        }
        else
        {
            if (objetoDerrota != null) objetoDerrota.SetActive(true);
        }

        // 4. Forzar el enfoque automático del teclado
        StartCoroutine(EnfocarBotonAlIniciar());
    }

    private IEnumerator EnfocarBotonAlIniciar()
    {
        yield return null; // Esperar un fotograma a que despierte el EventSystem

        if (botonPrimerEnfoque != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null); 
            EventSystem.current.SetSelectedGameObject(botonPrimerEnfoque); 
            Debug.Log($"[UI Resultados] Foco inicial clavado en: {botonPrimerEnfoque.name}");
        }
    }

    // ========================================================
    // 🔥 LAS FUNCIONALIDADES DE LOS 4 BOTONES 🔥
    // ========================================================

    /// <summary>
    /// BOTÓN 1: Reinicia el combate de forma inmediata
    /// </summary>
    public void BotonRevancha()
    {
        Debug.Log("Reiniciando el combate en la Arena de Pruebas...");
        SceneManager.LoadScene(escenaPelea);
    }

    /// <summary>
    /// BOTÓN 2: Regresa a la pantalla de selección de profesores
    /// </summary>
    public void BotonCambiarPersonaje()
    {
        Debug.Log("Regresando a la pantalla de selección de personajes...");
        SceneManager.LoadScene(escenaSeleccion);
    }

    /// <summary>
    /// BOTÓN 3: Regresa al menú principal del juego
    /// </summary>
    public void BotonIrAlMenu()
    {
        Debug.Log("Regresando al menú de inicio...");
        SceneManager.LoadScene(escenaMenu);
    }

    /// <summary>
    /// BOTÓN 4: Cierra el software por completo
    /// </summary>
    public void BotonSalirDelJuego()
    {
        Debug.Log("El jugador ha decidido cerrar el videojuego.");
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}