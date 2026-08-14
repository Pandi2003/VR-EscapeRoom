using UnityEngine;
using UnityEngine.Events;

public class FloorGestureReactor : MonoBehaviour
{
    [Header("Configuración del gesto")]
    public string gestureName = "ThumbsDown";

    [Header("Elementos a modificar en este piso")]
    public GameObject[] transparentWalls;
    public GameObject[] correctNumbers;
    public GameObject[] buttonsToShow;

    [Header("Cambio de material en otras paredes")]
    public GameObject[] wallsToChangeMaterial;
    public Material oldMaterial;
    public Material newMaterial;

    public UnityEvent onGesturePerformed;

    private bool isPlayerInside = false;
    private bool gestureApplied = false;
    private UnityEvent targetGestureEvent;

    void Start() {
        if (GestureManager.Instance != null) {
            // Registrar el gesto específico y obtener su UnityEvent
            targetGestureEvent = GestureManager.Instance.RegisterGesture(gestureName);
            if (targetGestureEvent != null)
                targetGestureEvent.AddListener(ReactToGesture);
            else
                Debug.LogError($"No se pudo registrar el gesto '{gestureName}' en GestureManager.");
        } else {
            Debug.LogError("No se encuentra GestureManager en la escena.");
        }
    }

    void OnDestroy() {
        if (GestureManager.Instance != null && targetGestureEvent != null) {
            targetGestureEvent.RemoveListener(ReactToGesture);
        }
    }

    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) isPlayerInside = true;
    }

    void OnTriggerExit(Collider other) {
        if (other.CompareTag("Player")) isPlayerInside = false;
    }

    void ReactToGesture() {
        if (!isPlayerInside || gestureApplied) return;

        gestureApplied = true;

        foreach (var wall in transparentWalls) if (wall) wall.SetActive(false);
        if (newMaterial != null) {
            foreach (var wall in wallsToChangeMaterial) {
                if (wall != null) {
                    Renderer rend = wall.GetComponent<Renderer>();
                    if (rend != null)
                        rend.material = newMaterial;
                    else
                        Debug.LogWarning(wall.name + " no tiene Renderer para cambiar material.");
                }
            }
        }
        foreach (var num in correctNumbers) if (num) num.SetActive(true);
        foreach (var btn in buttonsToShow) if (btn) btn.SetActive(true);

        onGesturePerformed.Invoke();
    }
}