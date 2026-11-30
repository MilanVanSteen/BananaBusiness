using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private Button nextButton;
    [SerializeField] private Transform endScreen;
    [SerializeField] private TMP_Text endText;
    [SerializeField] private Transform pauseScreen;
    
    private bool isPaused = false;
    public bool IsPaused => isPaused;

    private bool isEnded = false;
    public bool IsEnded => isEnded;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        nextButton.gameObject.SetActive(false);
        endScreen.gameObject.SetActive(false);
        pauseScreen.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if(isPaused)
            {
                ResumePause();
            }
            else
            {
                TriggerPause();
            }
        }
    }

    public void ShowNextButton(bool show)
    {
        nextButton.gameObject.SetActive(show);
    }

    private void TriggerPause()
    {
        if (isPaused) return;
        
        isPaused = true;
        Time.timeScale = 0f; // Freeze all physics and animations
        pauseScreen.gameObject.SetActive(true);
        Debug.Log("Game Paused");
    }

    private void ResumePause()
    {
        if (!isPaused) return;
        
        isPaused = false;
        Time.timeScale = 1f; // Resume normal time
        pauseScreen.gameObject.SetActive(false);
        Debug.Log("Game Resumed");
    }
    public void ResumePauseButton()
    {
        ResumePause();
    }

    public void SetPlayerWon(bool playerWon)
    {
        endText.text = playerWon ? "You Won!" : "You Lost!";
    }

    public void ShowEndScreen(bool show)
    {
        if(show == true){
            if (isEnded) return;

            isEnded = true;
            Time.timeScale = 0f;
            Debug.Log("Game Ended");
        }
        else
        {
            if (!isEnded) return;

            isEnded = false;
            Time.timeScale = 1f; // Resume normal time
            Debug.Log("End Screen Hidden, game restarted");
        }
        
        endScreen.gameObject.SetActive(show);
    }
}
