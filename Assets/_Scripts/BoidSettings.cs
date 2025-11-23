using UnityEngine;

[CreateAssetMenu(menuName = "Boids/Settings")]
public class BoidSettings : ScriptableObject {
    [Header("Settings do Movimento")]
    public float minSpeed = 2f;
    public float maxSpeed = 5f;
    
    [Header("Sensores")]
    public float perceptionRadius = 2.5f;
    public float avoidanceRadius = 1f;
    
    [Header("Pesos de Comportamento")]
    [Range(0, 10)] public float separationWeight = 2f; // Padrão para evitar colisão
    [Range(0, 10)] public float cohesionWeight = 1f;
    [Range(0, 10)] public float alignmentWeight = 1f;
    [Range(0, 10)] public float boundsWeight = 3f; // Peso para voltar ao centro

    [Header("Física")]
    public float maxSteerForce = 3f;

    [Header("Predador")]
    public float predatorPerceptionRadius = 5f; // Distância que eles veem o perigo
    [Range(0, 20)] public float fleeWeight = 10f; // Fuga deve ser prioritária
}