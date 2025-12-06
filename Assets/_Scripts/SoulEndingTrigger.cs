using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Only needed if you want the Restart function below

[RequireComponent(typeof(Collider))]
public class SoulEndingTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    [Tooltip("Tag of the player object that will trigger the end check.")]
    public string playerTag = "Player";

    [Header("Soul Manager")]
    [Tooltip("Reference to the script that tracks soulCount (e.g. EnemyDefeatSoulShieldChoice).")]
    public EnemyDefeatSoulShieldChoice soulManager;

    [Header("UI Screens")]
    [Tooltip("UI panel or canvas child to show when the player wins.")]
    public GameObject winScreen;

    [Tooltip("UI panel or canvas child to show when the player loses.")]
    public GameObject loseScreen;

    [Header("Behaviour")]
    [Tooltip("Pause the game when the result screen is shown.")]
    public bool pauseOnResult = true;

    private bool hasTriggered = false;

    private void Awake()
    {
        // Ensure this collider is a trigger
        Collider col = GetComponent<Collider>();
        if (col != null && !col.isTrigger)
        {
            col.isTrigger = true;
        }
    }

    private void Start()
    {
        // Auto-find soul manager if not assigned
        if (soulManager == null)
        {
            soulManager = FindObjectOfType<EnemyDefeatSoulShieldChoice>();
            if (soulManager == null)
            {
                Debug.LogWarning("SoulEndingTrigger: No EnemyDefeatSoulShieldChoice (soul manager) found in scene.");
            }
        }

        // Hide screens at start
        if (winScreen != null) winScreen.SetActive(false);
        if (loseScreen != null) loseScreen.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag))
            return;

        TriggerEnding();
    }

    // 2D version if you use 2D physics instead:
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        TriggerEnding();
    }

    private void TriggerEnding()
    {
        if (hasTriggered)
            return;

        hasTriggered = true;

        int souls = 0;

        if (soulManager != null)
        {
            souls = soulManager.soulCount;
        }
        else
        {
            Debug.LogWarning("SoulEndingTrigger: soulManager is null, assuming 0 souls.");
        }

        // Check soul count
        if (souls >= 2)
        {
            ShowWin();
        }
        else
        {
            ShowLose();
        }

        if (pauseOnResult)
        {
            Time.timeScale = 0f;
        }
    }

    private void ShowWin()
    {
        if (winScreen != null)
        {
            winScreen.SetActive(true);
        }
        else
        {
            Debug.Log("You Win! (No winScreen assigned.)");
        }
    }

    private void ShowLose()
    {
        if (loseScreen != null)
        {
            loseScreen.SetActive(true);
        }
        else
        {
            Debug.Log("You Lose! (No loseScreen assigned.)");
        }
    }

    // Optional: hook this to a button on your win/lose screens
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }
}
