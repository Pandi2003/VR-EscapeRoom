using UnityEngine;

public class DoorSlider : MonoBehaviour
{
    [Header("Configuración del deslizamiento")]
    public Vector3 slideDirection = Vector3.down; // Dirección del movimiento
    public float slideSpeed = 2f;                  // Velocidad a la que se desliza
    public float maxDistance = 3f;                  // Distancia total a recorrer
    public bool disableAfterSlide = false;          // ¿Desactivar la puerta al terminar?

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool isSliding = false;

    void Start() {
        // Guardamos la posición inicial y calculamos la posición final
        startPosition = transform.position;
        targetPosition = startPosition + slideDirection.normalized * maxDistance;
    }

    void Update() {
        if (isSliding) {
            // Movemos la puerta hacia el objetivo
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, slideSpeed * Time.deltaTime);

            // Si llegó al destino, detenemos el deslizamiento
            if (transform.position == targetPosition) {
                isSliding = false;
                if (disableAfterSlide) {
                    gameObject.SetActive(false); // Opcional: desactivar al final
                }
            }
        }
    }

    // Método público que será llamado desde KeyOpenDoor
    public void StartSliding() {
        isSliding = true;
    }
}