using UnityEngine;

public class KeyOpenDoor : MonoBehaviour
{
    [Tooltip("Arrastra aquí el GameObject de la llave.")]
    public GameObject key;

    [Tooltip("Arrastra aquí el GameObject de la puerta.")]
    public GameObject door;

    private bool doorOpen = false;

    private void OnTriggerEnter(Collider other) {
        if (doorOpen) return;

        // Comprobamos si el objeto que entró es nuestra llave
        if (other.gameObject == key) {
            OpenDoor();
        }
    }

    private void OpenDoor() {
        doorOpen = true;

        // Consumir la llave (desaparece)
        if (key != null) key.SetActive(false);

        // En lugar de desactivar la puerta, le pedimos que se deslice
        if (door != null) {
            DoorSlider slider = door.GetComponent<DoorSlider>();
            if (slider != null) {
                slider.StartSliding(); // ¡Aquí se inicia el movimiento!
            } else {
                Debug.LogWarning("La puerta no tiene componente DoorSlider. Se desactiva por defecto.");
                door.SetActive(false); // Fallback por si olvidamos asignar el script
            }
        }

        // Desactivar este trigger para que no vuelva a usarse
        gameObject.SetActive(false);
    }
}