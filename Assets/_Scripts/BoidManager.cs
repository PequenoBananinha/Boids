using System.Collections.Generic;
using UnityEngine;

public class BoidManager : MonoBehaviour {
    [Header("Configurações Gerais")]
    public BoidSettings settings;
    
    [Header("Spawner - Boids")]
    public Boid boidPrefab;
    public int spawnCount = 50;
    public float spawnRadius = 10f;

    [Header("Spawner - Predador")]
    public Predator predatorPrefab;
    public bool usePredator = true;

    [Header("Limites do Mundo")]
    public float boundsRadius = 15f; // Gizmo Amarelo

    // Listas internas
    private List<Boid> boids = new List<Boid>();
    private Predator currentPredator;

    void Start() {
        SpawnBoids();
        
        if (usePredator && predatorPrefab != null) {
            SpawnPredator();
        }
    }

    void Update() {
        Vector3 centerOfMassGlobal = Vector3.zero;

        foreach (var boid in boids) {
            // Acumula posições para o predador saber onde o grupo está
            centerOfMassGlobal += boid.transform.position;

            // Calcula todas as forças de Steering
            Vector3 steering = Vector3.zero;

            steering += CalculateFlocking(boid);     // Regras Boids (Separação, Coesão, Alinhamento)
            steering += CalculateBounds(boid);       // Manter na área
            steering += CalculatePredatorAvoidance(boid); // Fugir do Predador

            // Aplica a força (Limitada pelo maxSteerForce para dar peso)
            Vector3 acceleration = Vector3.ClampMagnitude(steering, settings.maxSteerForce);
            boid.velocity += acceleration * Time.deltaTime;

            // Clamp da Velocidade Final (Minimo/Maximo Velocidade)
            float speed = boid.velocity.magnitude;
            Vector3 dir = boid.velocity.normalized;
            speed = Mathf.Clamp(speed, settings.minSpeed, settings.maxSpeed);
            boid.velocity = dir * speed;

            // Atualiza Transform
            boid.UpdateBoidMovement();
        }

        // Atualiza o predador para perseguir o centro da massa
        if (currentPredator != null && boids.Count > 0) {
            centerOfMassGlobal /= boids.Count;
            currentPredator.Chase(centerOfMassGlobal);
        }
    }

    Vector3 CalculateFlocking(Boid boid) {
        Vector3 separation = Vector3.zero;
        Vector3 alignment = Vector3.zero;
        Vector3 cohesion = Vector3.zero;
        Vector3 flockCenter = Vector3.zero;

        int count = 0;

        foreach (var neighbor in boids) {
            if (neighbor == boid) continue;

            float d = Vector3.Distance(boid.transform.position, neighbor.transform.position);

            // Só calcula se estiver no raio de visão
            if (d < settings.perceptionRadius) {
                alignment += neighbor.velocity;
                flockCenter += neighbor.transform.position;

                // Separação (Inversamente proporcional à distância)
                if (d < settings.avoidanceRadius) {
                    Vector3 diff = boid.transform.position - neighbor.transform.position;
                    separation += diff / (d * d); 
                }
                count++;
            }
        }

        if (count == 0) return Vector3.zero;

        // Médias
        alignment /= count;
        flockCenter /= count;
        cohesion = flockCenter - boid.transform.position; // Vetor "Para onde ir"

        // Normaliza e aplica pesos
        alignment = alignment.normalized * settings.alignmentWeight;
        cohesion = cohesion.normalized * settings.cohesionWeight;
        separation = separation.normalized * settings.separationWeight;

        return alignment + cohesion + separation;
    }

    Vector3 CalculateBounds(Boid boid) {
        // Se o boid estiver a mais de X metros do centro (0,0,0)
        if (boid.transform.position.magnitude > boundsRadius) {
            // Retorna força apontando para o centro
            return -boid.transform.position.normalized * settings.boundsWeight;
        }
        return Vector3.zero;
    }

    Vector3 CalculatePredatorAvoidance(Boid boid) {
        if (currentPredator == null) return Vector3.zero;

        float distToPredator = Vector3.Distance(boid.transform.position, currentPredator.transform.position);

        if (distToPredator < settings.predatorPerceptionRadius) {
            // Vetor Fuga: Minha Posição - Posição Dele
            Vector3 fleeDir = boid.transform.position - currentPredator.transform.position;
            return fleeDir.normalized * settings.fleeWeight;
        }

        return Vector3.zero;
    }

    void SpawnBoids() {
        for (int i = 0; i < spawnCount; i++) {
            Vector3 pos = Random.insideUnitSphere * spawnRadius;
            Quaternion rot = Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), 0);
            
            Boid newBoid = Instantiate(boidPrefab, pos, rot, transform);
            newBoid.Initialize(settings, transform.forward * settings.minSpeed);
            boids.Add(newBoid);
        }
    }

    void SpawnPredator() {
        // Spawna no centro
        currentPredator = Instantiate(predatorPrefab, Vector3.zero, Quaternion.identity);
    }

    void OnDrawGizmos() {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, boundsRadius);
    }
}