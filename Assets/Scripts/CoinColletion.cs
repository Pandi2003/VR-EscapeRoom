using UnityEngine;
using Oculus.Interaction;

public class CollectableCoin : MonoBehaviour
{
    private InteractableUnityEventWrapper eventWrapper;
    
    [Header("Rotation Settings")]
    public float rotationSpeed = 90f;

    [Header("Audio")]
    public AudioClip pickupSound;

    void Start() {
        // Buscar el componente InteractableUnityEventWrapper en este mismo objeto
        eventWrapper = GetComponent<InteractableUnityEventWrapper>();
        
        if (eventWrapper != null) {
            // Suscribirse al evento WhenSelect (se dispara cuando agarran la moneda)
            eventWrapper.WhenSelect.AddListener(OnGrabbed);
        } else {
            Debug.LogWarning("No se encontró InteractableUnityEventWrapper en " + gameObject.name);
        }
    }

    void Update() {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
    }

    void OnGrabbed() {
        // Evitar ejecución si el objeto ya está siendo destruido
        if (this == null || gameObject == null) return;

        // Añadir al contador global
        if (CoinManager.instance != null) {
            CoinManager.instance.AddCoin(1);
        }
        
        // Reproducir sonido de recogida
        if (pickupSound != null) {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        } else {
            Debug.LogWarning("No se asignó un sonido de recogida a la moneda.");
        }

        // Destruir la moneda (desaparece al agarrarla)
        Destroy(gameObject);
    }
}