using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

public class SelectorPersonajes : MonoBehaviour
{
    [Header("Primer Enfoque")]
    [Tooltip("Arrastra aquí el objeto del MARCO de Jair (el que ahora tiene el Componente Button)")]
    public GameObject botonJair;

    [Header("Interfaz de Texto (TMP)")]
    [Tooltip("Arrastra aquí el TextMeshPro que está en el Canvas para mostrar las alertas")]
    public TextMeshProUGUI textoInfoCentral;

    [Header("Configuración de Escena")]
    public string nombreEscenaPelea = "Arena_Pruebas"; // Asegúrate de que este nombre coincida exactamente con el de tu escena de pelea

    private void Start()
    {
        // Establecer el letrero inicial de la pantalla
        if (textoInfoCentral != null)
        {
            textoInfoCentral.text = "SELECCIONA EL DOCENTE";
            textoInfoCentral.color = Color.cyan;
        }

        // Forzar a que el teclado empiece apuntando estrictamente a Jair
        StartCoroutine(EnfocarJairAlIniciar());
    }

    private IEnumerator EnfocarJairAlIniciar()
    {
        yield return null; // Esperar un frame a que el EventSystem termine de despertar

        if (botonJair != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null); // Limpiar rastros
            EventSystem.current.SetSelectedGameObject(botonJair); // Clavar el foco en Jair
            Debug.Log("[UI Selección] Foco inicial establecido con éxito en el botón de Jair.");
        }
    }

    // ========================================================
    // 🔥 ACCIONES CONECTADAS AL ON-CLICK DE LOS BOTONES 🔥
    // ========================================================

    /// <summary>
    /// Esta función la llamará el botón de Jair al presionar Enter o hacerle Click
    /// </summary>
    public void SeleccionarJair()
    {
        Debug.Log("¡Jair elegido! Cargando la arena del campus...");
        PlayerPrefs.SetString("LuchadorElegido", "Jair");
        PlayerPrefs.Save();

        SceneManager.LoadScene(nombreEscenaPelea);
    }

    /// <summary>
    /// Esta función la llamarán todos los demás marcos de los profesores bloqueados
    /// </summary>
    public void SeleccionarBloqueado()
    {
        Debug.Log("Intento de seleccionar un personaje no disponible.");
        StopAllCoroutines(); // Detener alertas previas para que no se pisen los tiempos
        StartCoroutine(MostrarEfectoBloqueo());
    }

    private IEnumerator MostrarEfectoBloqueo()
    {
        if (textoInfoCentral != null)
        {
            textoInfoCentral.text = "¡PERSONAJE NO DISPONIBLE EN ESTA VERSIÓN!";
            textoInfoCentral.color = Color.red; // Cambio visual a rojo de advertencia
        }

        // Mantener el letrero rojo en pantalla por 2 segundos
        yield return new WaitForSeconds(2f);

        if (textoInfoCentral != null)
        {
            textoInfoCentral.text = "SELECCIONA TU LUCHADOR";
            textoInfoCentral.color = Color.white; // Regresar al estado base
        }
    }
}