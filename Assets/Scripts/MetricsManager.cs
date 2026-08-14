using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class MetricsManager : MonoBehaviour
{
    public static MetricsManager Instance { get; private set; }

    [Header("Configuration")]
    public bool logOnDestroy = true;
    public string fileNamePrefix = "metrics";

    // Acumuladores
    private int totalCoins = 0;
    private int gachaballsOpened = 0;
    private float totalDistance = 0f;
    private Vector3 lastHeadPosition;
    private bool hasLastPosition = false;

    // Tiempos por piso (lista de tuplas: nombrePiso, tiempoEnSegundos)
    private List<(string floorName, float timeSpent)> floorTimes = new List<(string, float)>();
    private float currentFloorStartTime;
    private string currentFloorName = "Start";

    // Registro de intentos de código
    private List<CodeAttempt> codeAttempts = new List<CodeAttempt>();

    private class CodeAttempt {
        public string panelName;
        public float timestamp;
        public bool wasCorrect;
    }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            currentFloorStartTime = Time.time;
            Invoke(nameof(InitHeadPosition), 0.5f);
        } else {
            Destroy(gameObject);
        }
    }

    private void InitHeadPosition() {
        Camera cam = Camera.main;
        if (cam != null) {
            lastHeadPosition = cam.transform.position;
            hasLastPosition = true;
        }
    }

    private void Update() {
        if (hasLastPosition && Camera.main != null) {
            Vector3 newPos = Camera.main.transform.position;
            totalDistance += Vector3.Distance(lastHeadPosition, newPos);
            lastHeadPosition = newPos;
        }
    }

    // Métodos públicos
    public void AddCoin() {
        totalCoins++;
        Debug.Log($"[Metrics] Coin collected. Total: {totalCoins}");
    }

    public void RegisterGachaballOpened() {
        gachaballsOpened++;
        Debug.Log($"[Metrics] Gachaball opened. Total: {gachaballsOpened}");
    }

    public void StartFloor(string floorName) {
        float timeSpent = Time.time - currentFloorStartTime;
        if (!string.IsNullOrEmpty(currentFloorName)) {
            floorTimes.Add((currentFloorName, timeSpent));
            Debug.Log($"[Metrics] Floor '{currentFloorName}' completed in {timeSpent:F2} seconds");
        }
        currentFloorName = floorName;
        currentFloorStartTime = Time.time;
        Debug.Log($"[Metrics] Entered floor '{floorName}'");
    }

    public void RegisterCodeAttempt(string panelName, bool wasCorrect) {
        codeAttempts.Add(new CodeAttempt {
            panelName = panelName,
            timestamp = Time.time,
            wasCorrect = wasCorrect
        });
        Debug.Log($"[Metrics] Code attempt on panel '{panelName}': {(wasCorrect ? "CORRECT" : "WRONG")}");
    }

    public void SaveMetrics() {
        // Registrar tiempo del piso actual
        float timeSpent = Time.time - currentFloorStartTime;
        floorTimes.Add((currentFloorName, timeSpent));

        string path = Path.Combine(Application.persistentDataPath, $"{fileNamePrefix}_{System.DateTime.Now:yyyyMMdd_HHmmss}.csv");
        using (StreamWriter writer = new StreamWriter(path)) {
            // Resumen general
            writer.WriteLine("Metric,Value");
            writer.WriteLine($"TotalCoins,{totalCoins}");
            writer.WriteLine($"TotalDistanceMeters,{totalDistance:F2}");
            writer.WriteLine($"GachaballsOpened,{gachaballsOpened}");
            writer.WriteLine($"SessionDurationSeconds,{Time.time:F2}");
            writer.WriteLine();

            // Tiempos por piso
            writer.WriteLine("Floor,TimeSeconds");
            foreach (var ft in floorTimes) {
                writer.WriteLine($"{ft.floorName},{ft.timeSpent:F2}");
            }
            writer.WriteLine();

            // ---- NUEVO: Intentos de código por panel ----
            writer.WriteLine("PanelName,Timestamp,WasCorrect");
            foreach (var attempt in codeAttempts) {
                writer.WriteLine($"{attempt.panelName},{attempt.timestamp:F2},{attempt.wasCorrect}");
            }
        }
        Debug.Log($"[Metrics] Saved to {path}");
    }

    private void OnDestroy() {
        if (logOnDestroy && Instance == this) {
            SaveMetrics();
        }
    }
}