using UnityEngine;

public class Golpeador : MonoBehaviour
{
    [Header("Configuración del Golpe")]
    // NOTA DE BALANCING: Deja este valor en 5f de base. Modifícalo INDIVIDUALMENTE en el Inspector de Unity:
    // Mano Izquierda = 5, Mano Derecha = 7, Pies = 10.
    public float cantidadDano = 5f;
    
    [Tooltip("La etiqueta del objeto al que queremos hacerle daño (Player o Enemy)")]
    public string tagRival = "Enemy"; 

    private Collider miCollider;

    private void Start()
    {
        miCollider = GetComponent<Collider>();
        // El puño/pie empieza APAGADO por defecto para evitar daños residuales al caminar
        miCollider.enabled = false; 
    }

    private void OnTriggerEnter(Collider other)
    {
        // RASTREADOR DE SEGURIDAD: Nos dice qué tocó la hitbox en la consola
        Debug.Log($"[Golpeador] '{gameObject.name}' tocó a '{other.gameObject.name}' con Tag '{other.tag}'");

        if (other.CompareTag(tagRival))
        {
            Debug.Log($"<color=orange>[Golpeador] ¡Hitbox conectó con el rival! Aplicando {cantidadDano} de daño.</color>");

            // Buscamos el procesador de vida del contrincante
            SistemaVida vidaRival = other.GetComponent<SistemaVida>();
            
            if (vidaRival != null)
            {
                vidaRival.RecibirDano(cantidadDano);
                
                // Apagamos inmediatamente para evitar que un solo puño golpee múltiples veces por frame
                miCollider.enabled = false;
            }
            else
            {
                Debug.LogWarning($"[Golpeador] El rival '{other.gameObject.name}' tiene el Tag correcto pero le falta el script 'SistemaVida'.");
            }
        }
    }
}