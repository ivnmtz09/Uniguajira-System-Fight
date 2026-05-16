using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Movimiento : MonoBehaviour
{
    [Header("Estadísticas de Combate")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    [Header("Detección de Suelo")]
    public float groundCheckDistance = 0.3f;
    public LayerMask groundLayer;
    // Eliminamos la variable groundCheck; ahora usamos el centro del personaje.

    private Rigidbody rb;
    private Animator animator;
    
    private bool isGrounded;
    private bool isCrouching;
    private float horizontalInput;
    private bool jumpRequested;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        
        // VITAL 2.5D: Bloqueamos la posición en Z y todas las rotaciones físicas
        rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
    }

    void Update()
    {
        // 1. LEER INPUTS EN UPDATE
        horizontalInput = Input.GetAxisRaw("Horizontal");
        isCrouching = Input.GetKey(KeyCode.S);

        // SALTO: Solo si presiona W, está en el suelo y NO está agachado
        if (Input.GetKeyDown(KeyCode.W) && isGrounded && !isCrouching)
        {
            jumpRequested = true;
        }

        // Teclas de Combate
        if (Input.GetKeyDown(KeyCode.K)) animator.SetTrigger("PunchLeft");
        if (Input.GetKeyDown(KeyCode.J)) animator.SetTrigger("PunchRight");
        if (Input.GetKeyDown(KeyCode.L)) animator.SetTrigger("Kick");
        if (Input.GetKeyDown(KeyCode.I)) animator.SetBool("IsBlocking", true);
        if (Input.GetKeyUp(KeyCode.I)) animator.SetBool("IsBlocking", false);

        UpdateAnimator();
        HandleFacingDirection();
    }

    void FixedUpdate()
    {
        // 2. APLICAR FÍSICAS
        CheckGround();
        
        if (!isCrouching) 
        {
            Move();
        }
        else
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        }

        if (jumpRequested)
        {
            ApplyJump();
        }
    }

    void CheckGround()
    {
        // El método del profesor: Lanzar un rayo hacia abajo.
        // TRUCO PRO: Subimos el origen 0.1 metros para que nazca dentro del pie y no debajo de él.
        Vector3 origenRayo = transform.position + (Vector3.up * 0.1f);
        isGrounded = Physics.Raycast(origenRayo, Vector3.down, groundCheckDistance, groundLayer);
    }

    void Move()
    {
        Vector3 targetVelocity = new Vector3(horizontalInput * moveSpeed, rb.linearVelocity.y, 0f);
        rb.linearVelocity = targetVelocity;
    }

    void HandleFacingDirection()
    {
        if (horizontalInput > 0)
            transform.rotation = Quaternion.Euler(0, 90, 0); 
        else if (horizontalInput < 0)
            transform.rotation = Quaternion.Euler(0, -90, 0); 
    }

    void ApplyJump()
    {
        // TRUCO PRO 2: Resetear la velocidad Y a cero antes de aplicar la fuerza. 
        // Esto evita que las fuerzas de saltos anteriores se acumulen.
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        animator.SetTrigger("Jump");
        jumpRequested = false; 
    }

    void UpdateAnimator()
    {
        animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetBool("IsCrouching", isCrouching);
    }

    void OnDrawGizmos()
    {
        // Dibuja la línea roja del profesor en la pestaña Scene
        Gizmos.color = Color.red;
        Vector3 origenRayo = transform.position + (Vector3.up * 0.1f);
        Gizmos.DrawLine(origenRayo, origenRayo + Vector3.down * groundCheckDistance);
    }
}