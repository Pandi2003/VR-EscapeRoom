using UnityEngine;

public class TriggerInvisible : MonoBehaviour
{
    public GameObject invisibleObject;

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player") && invisibleObject != null) {
            invisibleObject.SetActive(false);
            // Opcional: Destroy(invisibleObject);
        }
    }
}