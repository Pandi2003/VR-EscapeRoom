using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class QuestionOptionsManagerWithReward : MonoBehaviour
{
    [System.Serializable]
    public struct Question
    {
        public string questionText;
        public string[] options; // 4 options
        public int correctOptionIndex; // index of the correct option (0 to 3)
    }

    [Header("Question Settings")]
    public Question[] questions;
    public int currentQuestionIndex = 0;

    [Header("UI References")]
    public TextMeshProUGUI questionTextUI;
    public Button[] optionButtons; // 4 buttons
    public TextMeshProUGUI feedbackText; // optional

    [Header("Colors")]
    public Color correctColor = Color.green;
    public Color incorrectColor = Color.red;
    public Color normalColor = Color.white;

    [Header("Time Between Questions")]
    public float waitTime = 2f;

    [Header("Coin Reward")]
    public GameObject coinToSpawn;
    public Transform spawnPoint;

    [Header("Ladder Activation")]
    public GameObject ladderToActivate;

    // Activación por proximidad
    [Header("Activation")]
    public Collider activationTrigger;

    private bool answerGiven = false;
    private bool quizCompleted = false;
    private bool quizFailed = false;
    private bool isActivated = false;
    private Color[] originalColors;

    void Start() {
        // Guardar colores originales de los botones
        originalColors = new Color[optionButtons.Length];
        for (int i = 0; i < optionButtons.Length; i++) {
            int index = i;
            optionButtons[i].onClick.AddListener(() => OnOptionSelected(index));

            Image img = optionButtons[i].GetComponent<Image>();
            if (img != null) originalColors[i] = img.color;
            else originalColors[i] = normalColor;

            // Inicialmente, deshabilitamos los botones y limpiamos su texto
            optionButtons[i].interactable = false;
            TextMeshProUGUI txt = optionButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null) txt.text = "";
        }

        // Limpiar el texto de la pregunta
        if (questionTextUI != null) questionTextUI.text = "";
        if (feedbackText != null) feedbackText.text = "";

        // Si no se asignó un trigger, usar el del mismo GameObject
        if (activationTrigger == null) 
            activationTrigger = GetComponent<Collider>();
        // Aseguramos que el trigger esté marcado como IsTrigger
        if (activationTrigger != null && !activationTrigger.isTrigger)
            Debug.LogWarning("El collider de activación no está marcado como Trigger. Actívelo en el Inspector.");
    }

    // Método público para activar el panel desde un trigger externo
    public void ActivatePanel() {
        if (isActivated) return;
        if (quizCompleted) return;

        isActivated = true;

        // Si hay preguntas, mostrar la primera
        if (questions.Length > 0) {
            ShowQuestion(currentQuestionIndex);
        } else {
            Debug.LogWarning("No questions configured");
        }

        // Desactivar el trigger
        if (activationTrigger != null) activationTrigger.enabled = false;
    }

    void ShowQuestion(int index) {
        if (index >= questions.Length) {
            if (!quizCompleted) QuizComplete();
            return;
        }

        answerGiven = false;
        Question q = questions[index];
        questionTextUI.text = q.questionText;

        for (int i = 0; i < optionButtons.Length; i++) {
            if (i < q.options.Length) {
                // Asignar texto al botón
                TextMeshProUGUI txt = optionButtons[i].GetComponentInChildren<TextMeshProUGUI>();
                if (txt != null) txt.text = q.options[i];

                // Restaurar color original
                Image img = optionButtons[i].GetComponent<Image>();
                if (img != null) img.color = originalColors[i];

                // Habilitar botón
                optionButtons[i].interactable = true;
            } else {
                // Si hay menos opciones, deshabilitar los extras y limpiar texto
                optionButtons[i].interactable = false;
                TextMeshProUGUI txt = optionButtons[i].GetComponentInChildren<TextMeshProUGUI>();
                if (txt != null) txt.text = "";
            }
        }

        if (feedbackText != null) feedbackText.text = "";
    }

    void OnOptionSelected(int optionIndex) {
        if (!isActivated) return;
        if (answerGiven) return;
        if (currentQuestionIndex >= questions.Length) return;

        answerGiven = true;

        bool isCorrect = (optionIndex == questions[currentQuestionIndex].correctOptionIndex);

        // Cambiar color del botón pulsado
        Image buttonImage = optionButtons[optionIndex].GetComponent<Image>();
        if (buttonImage != null) {
            buttonImage.color = isCorrect ? correctColor : incorrectColor;
        }

        // Feedback textual
        if (feedbackText != null) feedbackText.text = isCorrect ? "!Correcto!" : "Fallaste...";

        // Deshabilitar todos los botones para evitar más clics
        foreach (var btn in optionButtons) btn.interactable = false;

        // Si es incorrecta, marcar el quiz como fallido
        if (!isCorrect) {
            quizFailed = true;
        }

        // Avanzar a la siguiente pregunta
        StartCoroutine(WaitAndNext());
    }

    IEnumerator WaitAndNext() {
        yield return new WaitForSeconds(waitTime);
        currentQuestionIndex++;
        ShowQuestion(currentQuestionIndex);
    }

    void QuizComplete() {
        quizCompleted = true;

        if (quizFailed) {
            if (feedbackText != null) feedbackText.text = "Fallaste alguna pregunta. Te quedas sin la moneda";
        } else {
            if (feedbackText != null) feedbackText.text = "!Todas las respuestas son correctas! Generando moneda...";
            SpawnCoin();
        }

        // Activar la escalera si está asignada (independientemente de fallos)
        if (ladderToActivate != null) {
            ladderToActivate.SetActive(true);
            Debug.Log("Ladder activated");
        }

        // Desactivar interacción con el panel
        foreach (var btn in optionButtons) btn.interactable = false;
    }

    void SpawnCoin() {
        if (coinToSpawn == null) {
            Debug.LogWarning("Coin not assigned on spawn");
            return;
        }

        bool isPrefab = coinToSpawn.scene.name == null;

        if (isPrefab) {
            Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
            Instantiate(coinToSpawn, pos, Quaternion.identity);
        } else {
            coinToSpawn.SetActive(true);
            if (spawnPoint != null) coinToSpawn.transform.position = spawnPoint.position;
        }

        Debug.Log("Coin generated");
    }

    // Método opcional para ser llamado desde un trigger externo 
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) ActivatePanel();
    }
}