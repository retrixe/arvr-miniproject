using System.Collections;
using UnityEngine;
using TMPro;

public class SubtitleManager : MonoBehaviour
{
    [Header("UI Reference")]
    public GameObject subtitlePanel; // We added this! Drag your Panel here.
    public TextMeshProUGUI subtitleTextUI; // Drag your TextMeshPro object here

    [Header("Caption Timings")]
    [TextArea(2, 3)]
    public string[] captionLines; // The sentences to display
    public float[] displayTimes; // How long each sentence stays on screen

    void Start()
    {
        // 1. Hide the panel immediately when the scene loads
        //if (subtitlePanel != null) subtitlePanel.SetActive(false);

        if (subtitleTextUI != null)
        {
            subtitleTextUI.text = ""; // Clear text on start
            StartCoroutine(PlayCaptions());
        }
    }

    IEnumerator PlayCaptions()
    {
        // 2. Turn the panel ON right as the voiceover starts
        if (subtitlePanel != null) subtitlePanel.SetActive(true);

        // Loop through every line you wrote
        for (int i = 0; i < captionLines.Length; i++)
        {
            // Show the text
            subtitleTextUI.text = captionLines[i];
            
            // Wait for the amount of seconds you specified
            yield return new WaitForSeconds(displayTimes[i]);
        }

        // 3. Turn the panel OFF completely when the voiceover finishes
        if (subtitlePanel != null) subtitlePanel.SetActive(false);
        // Hide the text completely when the array finishes
        subtitleTextUI.text = "";
    }
}
