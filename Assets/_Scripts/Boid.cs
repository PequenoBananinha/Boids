using UnityEngine;

public class Boid : MonoBehaviour {
    // Estado atual do Boid
    [HideInInspector] public Vector3 velocity;
    
    // Referência às configurações (Injetada pelo Manager)
    private BoidSettings settings;

    // Inicialização "Manual"
    public void Initialize(BoidSettings settings, Vector3 startVelocity) {
        this.settings = settings;
        this.velocity = startVelocity;
    }

    public void UpdateBoidMovement() {
        // Se não tiver velocidade, não faz nada
        if (velocity.magnitude == 0) return;

        // Move o objeto baseado na velocidade atual
        transform.position += velocity * Time.deltaTime;

        // GameFeel  
        // O boid deve olhar para onde está indo.
        transform.forward = velocity; 
    }

    // Visualização para Debug
    private void OnDrawGizmosSelected() {
        if (settings == null) return;

        // Desenha a área de percepção
        Gizmos.color = new Color(0, 1, 0, 0.3f); // Verde transparente
        Gizmos.DrawWireSphere(transform.position, settings.perceptionRadius);

        // Desenha a área de evasão
        Gizmos.color = new Color(1, 0, 0, 0.3f); // Vermelho transparente
        Gizmos.DrawWireSphere(transform.position, settings.avoidanceRadius);
    }
}