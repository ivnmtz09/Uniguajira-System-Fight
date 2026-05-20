using UnityEngine;

public class IADocente : MonoBehaviour
{
    [Header("Configuración de IA")]
    [Tooltip("Distancia ultra-cercana configurada por el usuario (0.2). Si se queda pegado sin atacar, sube esto a 0.5 o baja el radio de su CapsuleCollider.")]
    public float distanciaAtaque = 0.5f; 
    public float velocidadMovimiento = 2.5f;
    public float tiempoEntreAtaques = 1.5f;

    [Header("Animaciones de Ataque")]
    public string triggerPunoDerecho = "PunchRight";
    public string triggerPunoIzquierdo = "PunchLeft";
    public string triggerPatada = "Kick";
    public string triggerSalto = "Jump";
    public string boolBloqueo = "IsBlocking";

    [Header("Física")]
    public float fuerzaSalto = 6f;

    private Transform jugador;
    private Animator animator;
    private Rigidbody rb;
    private SistemaVida miVida;
    private float temporizadorAtaque;

    private void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        miVida = GetComponent<SistemaVida>();
        
        // Busca automáticamente al estudiante usando su Tag 'Player'
        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador != null)
        {
            jugador = objJugador.transform;
        }
        else
        {
            Debug.LogError("IA Docente: No encontré al jugador. ¿Le pusiste el Tag 'Player' al estudiante?");
        }
    }

    private void Update()
    {
        // Cancelar IA si no hay rival o si Jair pasó a mejor vida
        if (jugador == null || miVida == null) return;
        if (animator.GetBool("EstaMuerto")) return;

        // Calcular la distancia estrictamente en el eje X (Esencial para 2.5D)
        float distanciaX = Mathf.Abs(transform.position.x - jugador.position.x);

        // Orientar a Jair para que siempre mire de frente al estudiante
        VoltearHaciaJugador();

        temporizadorAtaque += Time.deltaTime;

        if (distanciaX > distanciaAtaque)
        {
            // ESTADO: PERSEGUIR
            animator.SetFloat("Speed", 1f); 
            
            // Si estaba bloqueando, rompemos la guardia para que pueda caminar
            if (ParametroExiste(boolBloqueo)) animator.SetBool(boolBloqueo, false);
            
            // Moverse hacia el rival
            Vector3 direccion = (jugador.position - transform.position).normalized;
            transform.position += new Vector3(direccion.x, 0, 0) * velocidadMovimiento * Time.deltaTime;
        }
        else
        {
            // ESTADO: COMBATE CUERPO A CUERPO
            animator.SetFloat("Speed", 0f); // Se detiene en seco
            
            if (temporizadorAtaque >= tiempoEntreAtaques)
            {
                // 30% de probabilidad de decidir cubrirse de forma inteligente
                if (Random.value < 0.3f && ParametroExiste(boolBloqueo))
                {
                    animator.SetBool(boolBloqueo, true);
                    Debug.Log("IA Docente: Decidió cubrirse en guardia.");
                }
                else
                {
                    // Si decide no cubrirse, asegura apagar el bloqueo y ataca
                    if (ParametroExiste(boolBloqueo)) animator.SetBool(boolBloqueo, false);
                    LanzarAtaqueAleatorio();
                }
                temporizadorAtaque = 0f; // Reiniciar cronómetro
            }
        }
    }

    private void VoltearHaciaJugador()
    {
        if (jugador.position.x > transform.position.x)
            transform.rotation = Quaternion.Euler(0, 90, 0); // Mirar derecha
        else
            transform.rotation = Quaternion.Euler(0, -90, 0); // Mirar izquierda
    }

    private void LanzarAtaqueAleatorio()
    {
        // Elige un número al azar entre 0 y 3 para activar todo su arsenal
        int ataque = Random.Range(0, 4);
        string triggerAEjecutar = ataque switch
        {
            0 => triggerPunoDerecho,
            1 => triggerPunoIzquierdo,
            2 => triggerPatada,
            _ => triggerSalto // Caso 3
        };

        if (ParametroExiste(triggerAEjecutar))
        {
            animator.SetTrigger(triggerAEjecutar);
            
            // Si el ataque elegido fue el salto, le inyectamos el impulso físico real
            if (triggerAEjecutar == triggerSalto && rb != null)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
                rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
            }
            
            Debug.Log($"IA Docente: Lanzando ataque -> {triggerAEjecutar}");
        }
        else
        {
            Debug.LogWarning($"IA Docente: El parámetro '{triggerAEjecutar}' no existe en el Animator Controller.");
        }
    }

    private bool ParametroExiste(string nombre)
    {
        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == nombre) return true;
        }
        return false;
    }
}