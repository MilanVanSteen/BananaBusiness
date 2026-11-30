using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private Transform introText;
    [SerializeField] private Button startFirstRoundButton;

    [SerializeField] private TMP_Text turnText;
    [SerializeField] private Transform turnExplanationGroup;
    [SerializeField] private Transform stealExplanationGroup;
    [SerializeField] private Transform drawExplanationGroup;
    [SerializeField] private Button nextButton;
    [SerializeField] private Transform monkeyTextGroup;
    [SerializeField] private TMP_Text monkeyText;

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
        //introText.gameObject.SetActive(false);
        startFirstRoundButton.gameObject.SetActive(false);
        ShowRoundItems(false);
        turnExplanationGroup.gameObject.SetActive(false);
        stealExplanationGroup.gameObject.SetActive(false);
        drawExplanationGroup.gameObject.SetActive(false);
        monkeyTextGroup.gameObject.SetActive(false);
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

    public void ShowIntroText(bool show)
    {
        introText.gameObject.SetActive(show);
    }
    
    public void ShowStartFirstRoundButton(bool show)
    {
        startFirstRoundButton.gameObject.SetActive(show);
    }

    public void ShowRoundItems(bool show)
    {
        turnText.gameObject.SetActive(show);
        ShowNextButton(show);
    }
    public void UpdateTurnItems(bool isPlayerTurn)
    {
        if (isPlayerTurn)
        {
            turnText.text = "Turn: You";
            ShowTurnExplanationGroup(true);
            ShowNextButton(false);
        }
        else
        {
            turnText.text = "Turn: CPU";
            ShowNextButton(true);
        }
    }
    public void ShowNextButton(bool show)
    {
        nextButton.gameObject.SetActive(show);
    }
    public void ShowTurnExplanationGroup(bool show)
    {
        turnExplanationGroup.gameObject.SetActive(show);
    }
    public void ShowStealExplanationGroup(bool show)
    {
        stealExplanationGroup.gameObject.SetActive(show);
    }
    public void ShowDrawExplanationGroup(bool show)
    {
        drawExplanationGroup.gameObject.SetActive(show);
    }

    public void ShowMonkeyTextGroup(bool show)
    {
        monkeyTextGroup.gameObject.SetActive(show);
    }
    public void UpdateMonkeyText(string text)
    {
        monkeyText.text = text;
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
