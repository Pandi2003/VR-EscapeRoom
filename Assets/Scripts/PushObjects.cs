using UnityEngine;

public class PushObjects : MonoBehaviour
{
    // Variable para controlar la fuerza del empujón
    public float pushPower = 5.0f;

    void OnControllerColliderHit(ControllerColliderHit hit) {
        // Asegurarse de que el objeto que tocamos tiene un Rigidbody y no es Kinematic
        Rigidbody body = hit.collider.attachedRigidbody;
        if (body == null || body.isKinematic)
            return;

        // Para evitar que el jugador sea capaz de mover objetos enormes
        if (hit.moveDirection.y < -0.3f)
            return;

        // Calcular la dirección del empujón
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
        body.AddForce(pushDir * pushPower, ForceMode.Impulse);
    }
}