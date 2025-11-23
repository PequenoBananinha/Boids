using UnityEngine;

public class Predator : MonoBehaviour {
    public float speed = 4f; // Um pouco mais lento que o máx dos boids para dar chance
    public float turnSpeed = 2f;

    public void Chase(Vector3 targetPosition) {
        // Direção para o centro do cardume
        Vector3 direction = (targetPosition - transform.position).normalized;
        
        // Rotação suave para não ficar robótico
        if (direction != Vector3.zero) {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);
        }

        // Move para frente
        transform.position += transform.forward * speed * Time.deltaTime;
    }
}