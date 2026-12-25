using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Header("UI Panels")]
    public GameObject startPanel;
    public GameObject difficultyPanel;
    public GameObject gameplayPanel;
    public GameObject pausePanel;
    public GameObject finishPanel;

    [Header("Buttons")]
    public Button playButton;
    public Button pauseButton;
    public Button resumeButton;
    public Button restartButtonPause;
    public Button newGameButtonPause;
    public Button restartButtonFinish;
    public Button newGameButtonFinish;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        playButton.onClick.AddListener(OnPlayClicked);
        pauseButton.onClick.AddListener(OnPauseClicked);
        resumeButton.onClick.AddListener(OnResumeClicked);
        restartButtonPause.onClick.AddListener(OnRestartClicked);
        newGameButtonPause.onClick.AddListener(OnNewGameClicked);
        restartButtonFinish.onClick.AddListener(OnRestartClicked);
        newGameButtonFinish.onClick.AddListener(OnNewGameClicked);

        ShowStartPanel();
    }

    public void ShowStartPanel()
    {
        HideAll();
        startPanel.SetActive(true);
    }

    public void ShowDifficultyPanel()
    {
        HideAll();
        difficultyPanel.SetActive(true);
    }

    public void ShowGameplayPanel()
    {
        HideAll();
        gameplayPanel.SetActive(true);
    }

    public void ShowPausePanel()
    {
        pausePanel.SetActive(true);
    }

    public void ShowFinishPanel()
    {
        HideAll();
        finishPanel.SetActive(true);
    }

    public void HidePausePanel()
    {
        pausePanel.SetActive(false);
    }

    void HideAll()
    {
        startPanel.SetActive(false);
        difficultyPanel.SetActive(false);
        gameplayPanel.SetActive(false);
        pausePanel.SetActive(false);
        finishPanel.SetActive(false);
    }

    void OnPlayClicked()
    {
        ShowDifficultyPanel();
    }

    void OnPauseClicked()
    {
        ShowPausePanel();
    }

    void OnResumeClicked()
    {
        HidePausePanel();
    }

    void OnRestartClicked()
    {
        HidePausePanel();
        GameManager.instance.RestartGame();
    }

    void OnNewGameClicked()
    {
        HidePausePanel();
        ShowDifficultyPanel();
    }

    public bool IsFinishPanelActive()
    {
        return finishPanel != null && finishPanel.activeSelf;
    }

}
