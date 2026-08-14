using UnityEngine;

public class ActivateQuestionPanel : MonoBehaviour
{
    public QuestionOptionsManagerWithReward questionManager;

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player") && questionManager != null) {
            questionManager.ActivatePanel();
        }
    }
}