using UnityEngine;

public class GachaballTwoHandSplit : MonoBehaviour
{
    [Header("Referencias de la bola")]
    public GameObject topHalf;
    
    [Header("Quads a transformar")]
    public Renderer[] quadsToChange;
    public Material[] numberMaterials;

    [Header("Umbral de separación")]
    public float breakDistance = 0.2f;

    [Header("Audio")]
    public AudioSource audioToStop;

    private bool bottomGrabbed = false;
    private bool topGrabbed = false;
    private bool isSplit = false;
    private FixedJoint fixedJoint;

    void Start() {
        fixedJoint = GetComponent<FixedJoint>();
        if (fixedJoint == null) Debug.LogError("FixedJoint no encontrado en " + gameObject.name);
    }

    public void OnBottomGrabbed() => bottomGrabbed = true;
    public void OnBottomReleased() => bottomGrabbed = false;
    public void OnTopGrabbed() => topGrabbed = true;
    public void OnTopReleased() => topGrabbed = false;

    void Update() {
        if (isSplit) return;

        if (bottomGrabbed && topGrabbed) {
            float distance = Vector3.Distance(transform.position, topHalf.transform.position);
            if (distance >= breakDistance)
                Split();
        }
    }

    void Split() {
        isSplit = true;

        // Romper la unión física
        if (fixedJoint != null)
            Destroy(fixedJoint);

        // Cambiar el material de los quads
        if (quadsToChange != null && numberMaterials != null) {
            int count = Mathf.Min(quadsToChange.Length, numberMaterials.Length);
            for (int i = 0; i < count; i++) {
                if (quadsToChange[i] != null && numberMaterials[i] != null)
                {
                    quadsToChange[i].material = numberMaterials[i];
                }
            }
        }

        if (audioToStop != null) {
            audioToStop.Stop();
        }

        // Aplicar fuerzas para separar las mitades
        if (topHalf != null) {
            Rigidbody rbTop = topHalf.GetComponent<Rigidbody>();
            if (rbTop != null) rbTop.AddForce(Vector3.up * 2f, ForceMode.Impulse);
        }
        Rigidbody rbBottom = GetComponent<Rigidbody>();
        if (rbBottom != null) rbBottom.AddForce(Vector3.down * 2f, ForceMode.Impulse);
        if (MetricsManager.Instance != null) MetricsManager.Instance.RegisterGachaballOpened();
    }
}