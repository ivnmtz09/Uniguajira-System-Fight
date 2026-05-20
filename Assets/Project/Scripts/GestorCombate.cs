using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GestorCombate : MonoBehaviour
{
    public static GestorCombate Instancia { get; private set; }

    [Header("Referencias de UI")]
    [Tooltip("Arrastra aquí el componente de texto TextMeshPro que está entre las dos barras")]
    public TextMeshProUGUI textoCronometro;

    [Header("Luchadores")]
    public SistemaVida vidaEstudiante;
    public SistemaVida vidaDocente;

    [Header("Configuración de Ronda")]
    public float tiempoRonda = 99f;
    
    private float tiempoRestante;
    private bool combateActivo = true;

    private void Awake()
    {
        // Patrón Singleton para acceder fácil desde el Sistema de Vida
        if (Instancia == null) Instancia = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        tiempoRestante = tiempoRonda;
    }

    private void Update()
    {
        if (!combateActivo) return;

        // Disminuir el tiempo frame por frame
        tiempoRestante -= Time.deltaTime;

        // Mostrar el tiempo en la UI (Redondeando hacia arriba para que se vea limpio)
        if (textoCronometro != null)
        {
            textoCronometro.text = Mathf.CeilToInt(tiempoRestante).ToString();
        }

        // CONDICIÓN 1: El tiempo llegó a 0
        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            if (textoCronometro != null) textoCronometro.text = "0";
            EvaluarFinDeTiempo();
        }
    }

    /// <summary>
    /// Lógica que decide qué pasa cuando el contador llega a 0
    /// </summary>
    private void EvaluarFinDeTiempo()
    {
        combateActivo = false;

        float pctEstudiante = vidaEstudiante.ObtenerPorcentajeVida();
        float pctDocente = vidaDocente.ObtenerPorcentajeVida();

        // CASO A: Empate exacto en vida -> Revancha instantánea de una
        if (Mathf.Approximately(pctEstudiante, pctDocente))
        {
            Debug.Log("<color=yellow>¡EMPATE POR TIEMPO! Reiniciando combate inmediato...</color>");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        // CASO B: Alguien tiene más vida -> Se va a resultados
        else
        {
            string ganador = (pctEstudiante > pctDocente) ? "Estudiante" : "Docente";
            PlayerPrefs.SetString("Ganador", ganador);
            PlayerPrefs.Save();

            Debug.Log($"El tiempo terminó. Ganador por puntos de vida: {ganador}");
            SceneManager.LoadScene("3_Pantalla_Resultados");
        }
    }

    /// <summary>
    /// CONDICIÓN 2: Alguien muere antes de que el tiempo llegue a 0
    /// </summary>
    public void NotificarKODirecto(string tagPerdedor)
    {
        if (!combateActivo) return;
        combateActivo = false;

        // Definir ganador basándonos en quién perdió
        string ganador = (tagPerdedor == "Player") ? "Docente" : "Estudiante";
        PlayerPrefs.SetString("Ganador", ganador);
        PlayerPrefs.Save();

        // Truco Pro: Esperamos 2.5 segundos para dejar que la espectacular animación 
        // de caída que arreglamos termine de reproducirse antes de cortar la pantalla
        StartCoroutine(RetrasoResultados());
    }

    private IEnumerator RetrasoResultados()
    {
        yield return new WaitForSeconds(2.5f);
        SceneManager.LoadScene("3_Pantalla_Resultados");
    }
}