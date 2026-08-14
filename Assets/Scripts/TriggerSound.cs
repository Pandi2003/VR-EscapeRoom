using UnityEngine;

public class TriggerSound : MonoBehaviour
{
    private AudioSource audioSource;
    private bool hasPlayed = false;

    void Start() {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other) {
        // Solo si no ha sonado antes y el objeto que entra es el jugador
        if (!hasPlayed && other.CompareTag("Player")) {
            hasPlayed = true;
            Invoke(nameof(PlaySound), 1f); // Retraso de 1 segundo
        }
    }

    void PlaySound() {
        if (audioSource != null) audioSource.Play();
    }
}