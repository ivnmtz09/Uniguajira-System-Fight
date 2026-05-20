using UnityEngine;
using UnityEngine.UI;

public class ControladorSeleccion : MonoBehaviour
{
    [Header("Cubiertas de Bloqueo")]
    [Tooltip("Arrastra aquí los objetos negros opacos en orden: Elemento 0 = Cubierta Lvl 2, Elemento 1 = Lvl 3...")]
    [SerializeField] private GameObject[] cubiertasNiveles; 
    // Nota: El nivel 1 no necesita cubierta porque siempre está desbloqueado.

    private void Start()
    {
        ActualizarInterfazDesbloqueos();
    }

    /// <summary>
    /// Revisa el progreso actual y apaga las cubiertas de los niveles disponibles.
    /// </summary>
    public void ActualizarInterfazDesbloqueos()
    {
        // Si por alguna razón no existe el ProgresoManager en escena, no hace nada para evitar errores
        if (ProgresoManager.Instancia == null) return;

        int progresoActual = ProgresoManager.Instancia.nivelMaximoDesbloqueado;

        // Recorremos el array de cubiertas
        for (int i = 0; i < cubiertasNiveles.Length; i++)
        {
            // El índice 0 del array corresponde al Nivel 2.
            int nivelDeEstaCubierta = i + 2; 

            if (progresoActual >= nivelDeEstaCubierta)
            {
                // Si el jugador ya superó o igualó el nivel, APAGAMOS la cubierta negra
                cubiertasNiveles[i].SetActive(false);
            }
            else
            {
                // Si no ha llegado a ese nivel, nos aseguramos de que esté BIEN BLOQUEADO (Prendido)
                cubiertasNiveles[i].SetActive(true);
            }
        }
    }
}