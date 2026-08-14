using UnityEngine;

public class GachaballInitialPusher : MonoBehaviour
{
    [Header("Fuerza aleatoria")]
    public float randomForceRange = 1f;      // Fuerza horizontal máxima
    public float randomTorqueRange = 3f;     // Giro aleatorio

    void Start() {
        // Recorre todos los hijos
        foreach (Transform ball in transform) {
            // Busca la parte Bottom dentro de cada bola
            Transform bottom = ball.Find("Bottom");
            if (bottom == null) {
                Debug.LogWarning("No se encontró 'Bottom' en " + ball.name);
                continue;
            }

            Rigidbody rb = bottom.GetComponent<Rigidbody>();
            if (rb != null) {
                // Fuerza horizontal aleatoria
                Vector3 randomForce = new Vector3(
                    Random.Range(-randomForceRange, randomForceRange),
                    0,
                    Random.Range(-randomForceRange, randomForceRange)
                );
                rb.AddForce(randomForce, ForceMode.Impulse);

                // Giro aleatorio en todas direcciones
                Vector3 randomTorque = Random.insideUnitSphere * randomTorqueRange;
                rb.AddTorque(randomTorque, ForceMode.Impulse);
            }
        }
    }
}