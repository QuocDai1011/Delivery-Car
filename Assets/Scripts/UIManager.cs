using System;
using System.Collections;
using System.Collections.Generic;
using DefaultNamespace;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField] Text ScoreText;
    [SerializeField] Text StatusStockText;
    [SerializeField] Text TimeText;
    [SerializeField] Text LevelText;
 
    private float remainingTime;
   // private Player m_player;
    private Coroutine countdownCoroutine;
    private bool isPaused = false;

    public GameObject StartPanel;
    public GameObject PlayingPanel;
    public GameObject TutorialPanel;
    public GameObject GameOverPanel;
    public GameObject LevelCompletePanel;
    public GameObject WinPanel;
    public GameObject PausePanel;
    
    public static bool IsRetry = false;

    private void Awake()
    {
        Player.m_gameState = GameState.Starting;
        //m_player = FindObjectOfType<Player>();
    }

    private void Start()
    {
        Time.timeScale = 1f;
        StatusStockText.gameObject.SetActive(false);
        SetLevelText(GamePlayManager.Level);

        if (IsRetry)
        {
            IsRetry = false;

            StartPanel.SetActive(false);
            GameOverPanel.SetActive(false);
            PlayingPanel.SetActive(true);

            Player.m_gameState = GameState.Playing;
            SetTimeText(2, 0);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Player.m_gameState == GameState.Playing)
            {
                PauseGame();
            }else if (isPaused)
            {
                ResumeGame();
            }
        }
    }

    public void SetScoreText(int score, int maxScore)
    {
        string text = "Đã giao: " + score + "/" + maxScore;
        ScoreText.text = text;
        if (score == maxScore)
        {
            if (GamePlayManager.Level < 3)
            {
                Player.m_gameState = GameState.LevelComplete;
                ShowLevelCompletePanel(true);
            }
            else
            {
                Player.m_gameState = GameState.Win;
                ShowWinPanel(true);
            }
        }
    }

    public void SetTimeText(int minutes, int seconds)
    {
        if (Player.m_gameState != GameState.Playing) return;

        remainingTime = minutes * 60 + seconds;

        if (countdownCoroutine != null)
            StopCoroutine(countdownCoroutine);

        countdownCoroutine = StartCoroutine(Countdown());
    }

    public void SetLevelText(int level)
    {
        //if (Player.m_gameState != GameState.Playing) return;
        LevelText.text = "Level " + level;
    }

    public void ShowStatusStockText(bool status)
    {
        StartCoroutine(DisplayStatusStock(status));
         // true là nhận hàng, false là giao hàng
    }

    public void ShowLevelCompletePanel(bool status)
    {
        PlayingPanel.SetActive(!status);
        LevelCompletePanel.SetActive(status);
    }

    IEnumerator DisplayStatusStock(bool status)
    {
        // Bật text
        StatusStockText.gameObject.SetActive(true);

        // Set nội dung
        if (status)
            StatusStockText.text = "Nhận hàng thành công!";
        else
            StatusStockText.text = "Giao hàng thành công!";

        // Hiển thị 2 giây
        yield return new WaitForSeconds(2f);

        // Tắt text
        StatusStockText.gameObject.SetActive(false);
    }
    
    IEnumerator Countdown()
    {
        while (remainingTime > 0)
        {
            if (Player.m_gameState != GameState.Playing)
                yield break;   // Dừng ngay nếu không còn Playing

            remainingTime -= Time.deltaTime;

            int displayMinutes = Mathf.FloorToInt(remainingTime / 60f);
            int displaySeconds = Mathf.FloorToInt(remainingTime % 60f);

            TimeText.text = $"{displayMinutes:00}:{displaySeconds:00}";

            yield return null;
        }

        TimeText.text = "00:00";
        ShowGameOver();
    }

    public void StartGame()
    {
        Player.m_gameState = GameState.Playing;
        StartPanel.SetActive(false);
        PlayingPanel.SetActive(true);
        SetTimeText(2, 0);
    }

    public void ShowTutorial()
    {
        PlayingPanel.SetActive(false);
        StartPanel.SetActive(false);
        TutorialPanel.SetActive(true);
    }

    public void ShowGameOver()
    {
        Player.m_gameState = GameState.GameOver;
        PlayingPanel.SetActive(false);
        StartPanel.SetActive(false);
        GameOverPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Quit game");
        Application.Quit();
    }

    public void RetryGame()
    {
        Time.timeScale = 1f;   
        IsRetry = true;
        GamePlayManager.Level = 1;
        Player.m_gameState = GameState.Playing;
        Debug.Log("Retry game");
        SceneManager.LoadScene("GamePlay1");
    }
    
    public void RetryGameInLevelComplete()
    {
        if (GamePlayManager.Level < 1 || GamePlayManager.Level > 3) return;
        Time.timeScale = 1f;   
        IsRetry = true;
        if (GamePlayManager.Level == 2)
        {
            GamePlayManager.Level = 2;
            SceneManager.LoadScene("GamePlay2");
        }else if (GamePlayManager.Level == 3)
        {
            GamePlayManager.Level = 3;
            SceneManager.LoadScene("GamePlay3");
        }
        else
        {
            GamePlayManager.Level = 1;
            SceneManager.LoadScene("GamePlay1");
        }
    }

    public void GoToHomeGame()
    {
        IsRetry = false;
        GamePlayManager.Level = 1;
        SceneManager.LoadScene("GamePlay1");
    }

    public void GoToNextLevel()
    {
        GamePlayManager.Level++;
        switch (GamePlayManager.Level)
        {
            case 1:
            {
                IsRetry = true;
                SceneManager.LoadScene("GamePlay1");
                break;
            }
            case 2:
            {
                IsRetry = true;
                SceneManager.LoadScene("GamePlay2");
                break;
            }
            case 3:
            {
                IsRetry = true;
                SceneManager.LoadScene("GamePlay3");
                break;
            }
            default: break;
        }
    }

    public void ShowWinPanel(bool isShow)
    {
        PlayingPanel.SetActive(!isShow);
        StartPanel.SetActive(!isShow);
        LevelCompletePanel.SetActive(!isShow);
        WinPanel.SetActive(isShow);
    }
    
    public void PauseGame()
    {
        isPaused = true;
        Player.m_gameState = GameState.Pause;

        Time.timeScale = 0f; // Dừng toàn bộ game

        PlayingPanel.SetActive(false);
        PausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Player.m_gameState = GameState.Playing;

        Time.timeScale = 1f; // Chạy lại
        
        PausePanel.SetActive(false);
        PlayingPanel.SetActive(true);
    }
    
}
