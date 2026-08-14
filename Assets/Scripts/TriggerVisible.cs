using UnityEngine;

public class TriggerVisible : MonoBehaviour
{
    [Tooltip("Arrastra aquí el GameObject de la pared que quieres reactivar.")]
    public GameObject visibleObject;

    private bool active = false;

    private void OnTriggerEnter(Collider other) {
        // Verifica que el objeto que entra sea el jugador, que no se haya activado ya y que la referencia no sea nula
        if (other.CompareTag("Player") && !active && visibleObject != null) {
            visibleObject.SetActive(true);
            active = true;

            // Opcional: desactivar este trigger para que no vuelva a usarse
            // gameObject.SetActive(false);
        }
    }
}