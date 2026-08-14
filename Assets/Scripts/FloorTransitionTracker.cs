using UnityEngine;

public class FloorTransitionTracker : MonoBehaviour
{
    [Tooltip("Nombre del piso que se activa al entrar en este trigger")]
    public string floorName;

    private bool triggered = false; // Para evitar múltiples activaciones

    private void OnTriggerEnter(Collider other) {
        if (!triggered && other.CompareTag("Player")) {
            triggered = true;
            MetricsManager.Instance.StartFloor(floorName);
            // Desactivar el trigger para que no se vuelva a activar si el usuario retrocede
            GetComponent<Collider>().enabled = false;
        }
    }
}