using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class GestureManager : MonoBehaviour
{
    public static GestureManager Instance { get; private set; }

    // Diccionario para almacenar eventos por nombre de gesto
    private Dictionary<string, UnityEvent> gestureEvents = new Dictionary<string, UnityEvent>();

    // Evento genérico (por si quieres suscribirte a cualquier gesto)
    public UnityEvent OnAnyGesture;

    private void Awake() {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    /// <summary>
    /// Registra un evento para un gesto específico. 
    /// Si el gesto ya existe, devuelve el evento existente.
    /// </summary>
    public UnityEvent RegisterGesture(string gestureName) {
        if (!gestureEvents.ContainsKey(gestureName)) {
            gestureEvents[gestureName] = new UnityEvent();
        }
        return gestureEvents[gestureName];
    }

    /// <summary>
    /// Dispara el gesto con el nombre especificado.
    /// </summary>
    public void TriggerGesture(string gestureName) {
        if (gestureEvents.TryGetValue(gestureName, out UnityEvent evt)) {
            evt.Invoke();
        }
        OnAnyGesture?.Invoke();
    }
}