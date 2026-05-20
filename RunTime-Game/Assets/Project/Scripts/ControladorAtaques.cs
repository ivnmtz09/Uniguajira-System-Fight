using UnityEngine;

public class ControladorAtaques : MonoBehaviour
{
    [Header("Colisionadores de Ataque (Hitboxes)")]
    public Collider manoDerecha;
    public Collider manoIzquierda;
    public Collider pieDerecho;
    public Collider pieIzquierdo;

    // ==========================================
    // Funciones para encender (Animation Events)
    // ==========================================
    public void ActivarManoDerecha() 
    { 
        if(manoDerecha != null) manoDerecha.enabled = true; 
    }

    public void ActivarManoIzquierda() 
    { 
        if(manoIzquierda != null) manoIzquierda.enabled = true; 
    }

    public void ActivarPieDerecho() 
    { 
        if(pieDerecho != null) pieDerecho.enabled = true; 
    }

    public void ActivarPieIzquierdo() 
    { 
        if(pieIzquierdo != null) pieIzquierdo.enabled = true; 
    }

    // ==========================================
    // Función para apagar (Animation Events)
    // ==========================================
    public void ApagarColisionadores()
    {
        if(manoDerecha != null) manoDerecha.enabled = false;
        if(manoIzquierda != null) manoIzquierda.enabled = false;
        if(pieDerecho != null) pieDerecho.enabled = false;
        if(pieIzquierdo != null) pieIzquierdo.enabled = false;
    }
}