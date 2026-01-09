using UnityEngine;
using System.Runtime.InteropServices;
using TMPro;

public class QuitButton : MonoBehaviour
{
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    [SerializeField] private GameObject button;
    [SerializeField] private TextMeshProUGUI text;
    void Start () {
#if UNITY_EDITOR
        button.SetActive(true);
        text.text = "Du hast die Aufgabe beendet. Du kannst diese Aufgabe nun Verlassen, oder noch weiter rumprobieren.";
#elif UNITY_WEBGL
        button.SetActive(false);
        text.text = "Du hast die Aufgabe beendet. Du kannst diese Aufgabe nun Verlassen, indem du das Headset absetzt, oder noch weiter rumprobieren.";
#else
        button.SetActive(true);
        text.text = "Du hast die Aufgabe beendet. Du kannst diese Aufgabe nun Verlassen, oder noch weiter rumprobieren.";
#endif
    }

}
