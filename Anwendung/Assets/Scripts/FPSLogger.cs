using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;
using TMPro;

public class FPSLogger : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI fps_text;
    // Declare SaveFile function only for WebGL build
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void SaveFile(string filename, string data);
#endif

    private List<string> fpsData = new List<string>(); // To store FPS values
    private float sampleInterval = 1f / 10f; // 6 samples per second (0.166 seconds)
    private float runtimeDuration = 60f;   // Total logging duration in seconds
    private float elapsedTime = 0f;        // Time counter

    private int frameCount = 0;            // Frame count
    private float frameTime = 0f;          // Frame time accumulator

    private bool isLoggingComplete = false;

    void Start()
    {
        // Add CSV Header
        fpsData.Add("Time (s),FPS");
        StartCoroutine(LogFPS());
    }

    void Update()
    {
        if (!isLoggingComplete)
        {
            // Track frames and frame time
            frameCount++;
            frameTime += Time.unscaledDeltaTime;
            fps_text.text = "" + (int)(frameCount / frameTime) + " FPS";
        }
    }

    IEnumerator LogFPS()
    {
        while (elapsedTime < runtimeDuration)
        {
            yield return new WaitForSeconds(sampleInterval);

            // Calculate average FPS during the interval
            float fps = frameCount / frameTime;
            frameCount = 0;
            frameTime = 0f;

            elapsedTime += sampleInterval;

            // Add the data to the list
            fpsData.Add($"{elapsedTime:F2},{fps:F2}");
        }

        // Stop logging and save data
        isLoggingComplete = true;
        TriggerFileDownload();
    }

    private void TriggerFileDownload()
    {
        // Combine all data into a single CSV string
        StringBuilder csvBuilder = new StringBuilder();
        foreach (string line in fpsData)
        {
            csvBuilder.AppendLine(line);
        }

        string csvContent = csvBuilder.ToString();
        string filename = "PerformanceData.csv";

        // Ensure code execution based on the build type
#if UNITY_WEBGL && !UNITY_EDITOR
        // Call the JavaScript function in WebGL
        SaveFile(filename, csvContent);
#else
        // Debugging in the Editor or non-WebGL platforms
        Debug.Log("File saving only works in WebGL builds.");
        Debug.Log($"CSV Content:\n{csvContent}");
#endif
    }
}
