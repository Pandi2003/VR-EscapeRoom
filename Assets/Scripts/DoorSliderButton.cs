using UnityEngine;

public class DoorSliderButton : MonoBehaviour
{
    [Header("Configuración")]
    public Vector3 slideDirection = Vector3.down; // Dirección del deslizamiento
    public float slideSpeed = 2f;                  // Velocidad de movimiento
    public float maxDistance = 3f;                  // Distancia máxima que se deslizará

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool isPressed = false;

    void Start()
    {
        // Guardamos la posición inicial de la puerta
        startPosition = transform.position;
        // Calculamos la posición final (hacia abajo)
        targetPosition = startPosition + slideDirection.normalized * maxDistance;
    }

    void Update()
    {
        if (isPressed)
        {
            // Mueve la puerta hacia abajo mientras se mantiene pulsado
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, slideSpeed * Time.deltaTime);
        }
        // Si quieres que la puerta regrese al soltar, puedes añadir un else aquí
    }

    // Métodos que serán llamados desde el evento del botón
    public void StartSliding()
    {
        isPressed = true;
    }

    public void StopSliding()
    {
        isPressed = false;
    }
}