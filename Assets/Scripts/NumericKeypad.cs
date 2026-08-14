using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class NumericKeypad : MonoBehaviour
{
    [Header("Configuración del código")]
    public string correctCode = "1234";
    public int maxDigits = 4;

    [Header("Referencias UI")]
    public TMP_Text displayText;
    public Button[] numberButtons;
    public Button clearButton;
    public Button enterButton;

    [Header("Puerta / Pared a deslizar")]
    public GameObject wallToSlide;
    public float slideDelay = 0f;

    private string currentInput = "";
    private bool alreadyOpened = false;

    void Start() {
        for (int i = 0; i < numberButtons.Length && i < 10; i++)
        {
            int digit = i;
            numberButtons[i].onClick.AddListener(() => AddDigit(digit));
        }
        if (clearButton != null) clearButton.onClick.AddListener(ClearCode);
        if (enterButton != null) enterButton.onClick.AddListener(EnterCode);
        Debug.Log("Listeners asignados. Total botones: " + numberButtons.Length);
        Debug.Log("Listeners asignados AAAAAAAAAA");
        Debug.Log("Listeners asignados BBBBBBBBBB");
        
        // Inicializa el display con guiones bajos
        UpdateDisplay();
    }

    public void AddDigit(int digit) {
        Debug.Log($"AddDigit llamado con {digit}");
        if (alreadyOpened) return;
        if (currentInput.Length < maxDigits) {
            currentInput += digit.ToString();
            UpdateDisplay();
        }
    }

    public void ClearCode() {
        Debug.Log("ClearCode llamado");
        if (alreadyOpened) return;
        currentInput = "";
        UpdateDisplay();
    }

    public void EnterCode() {
        Debug.Log("EnterCode llamado");
        if (alreadyOpened) return;
        bool isCorrect = (currentInput == correctCode);
        
        // Registrar el intento en métricas
        if (MetricsManager.Instance != null) MetricsManager.Instance.RegisterCodeAttempt(gameObject.name, isCorrect);
        
        if (isCorrect) {
            alreadyOpened = true;
            StartCoroutine(OpenDoor());
        } else {
            StartCoroutine(ShowWrongFeedback());
        }
    }

    private void UpdateDisplay() {
        if (displayText == null) {
            Debug.LogError("displayText no asignado");
            return;
        }

        if (string.IsNullOrEmpty(currentInput)) {
            displayText.text = "Enter the code";
        } else {
            string displayed = currentInput;
            while (displayed.Length < maxDigits)
                displayed += "_";
            displayText.text = displayed;
        }
    }

    private IEnumerator OpenDoor() {
        if (slideDelay > 0f) yield return new WaitForSeconds(slideDelay);
        if (wallToSlide == null) yield break;

        // Puerta sencilla
        DoorSlider singleSlider = wallToSlide.GetComponent<DoorSlider>();
        if (singleSlider != null) {
            singleSlider.StartSliding();
            yield break;
        }

        // Puerta con hijos que deslizar
        DoorSlider[] childSliders = wallToSlide.GetComponentsInChildren<DoorSlider>(true);
        if (childSliders.Length > 0) {
            foreach (DoorSlider slider in childSliders) {
                slider.StartSliding();
            }
            Debug.Log($"Puerta compleja: {childSliders.Length} partes deslizadas.");
            yield break;
        }

        // Si no hay DoorSlider, desactivar el objeto
        Debug.LogWarning("No se encontró DoorSlider. Desactivando objeto (comportamiento legacy).");
        wallToSlide.SetActive(false);
    }

    private IEnumerator ShowWrongFeedback() {
        Color originalColor = displayText.color;
        displayText.color = Color.red;
        yield return new WaitForSeconds(0.5f);
        displayText.color = originalColor;
        ClearCode();
    }
}