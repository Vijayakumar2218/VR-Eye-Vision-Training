
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI exesScreen;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverScoreText;
    public Image fadeimage;

    public Blade leftBlade;
    public Blade rightBlade;

    private int bombCount = 0;
    private int score = 0;

    private spawner spawner;
    private bool isGameOver;
    private bool isBombFlashing;

    private void Awake()
    {
        spawner = FindAnyObjectByType<spawner>();
    }

    private void Start()
    {
        NewGame();
        StartCoroutine(FadeIn());
    }

    private void SetBladesEnabled(bool state)
    {
        if (leftBlade != null)
            leftBlade.enabled = state;

        if (rightBlade != null)
            rightBlade.enabled = state;
    }

    private IEnumerator FadeIn()
    {
        if (fadeimage == null)
            yield break;

        fadeimage.color = Color.black;
        fadeimage.raycastTarget = false;

        float elapsed = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            float t = Mathf.Clamp01(elapsed / duration);

            fadeimage.color = Color.Lerp(
                Color.black, Color.clear, t);

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        fadeimage.color = Color.clear;
    }

    private void NewGame()
    {
        Time.timeScale = 1f;

        isGameOver = false;
        isBombFlashing = false;

        bombCount = 0;
        score = 0;

        SetBladesEnabled(true);

        if (spawner != null)
            spawner.enabled = true;

        if (exesScreen != null)
            exesScreen.text = "";

        UpdateScoreUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        ClearScene();
    }

    private void ClearScene()
    {
        GameObject[] fruits =
            GameObject.FindGameObjectsWithTag("Fruit");

        foreach (GameObject fruit in fruits)
            Destroy(fruit);

        GameObject[] bombs =
            GameObject.FindGameObjectsWithTag("Bomb");

        foreach (GameObject bomb in bombs)
            Destroy(bomb);
    }

    public void AddScore(int points)
    {
        if (isGameOver)
            return;

        score += points;
        UpdateScoreUI();
    }

    public void increse_exes()
    {
        if (isGameOver)
            return;

        score = Mathf.Max(0, score - 1);
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = score.ToString();
    }

    public void Bombed()
    {
        if (isGameOver || isBombFlashing)
            return;

        bombCount++;

        string exes = new string('X', bombCount);

        if (exesScreen != null)
            exesScreen.text = exes;

        if (bombCount >= 3)
        {
            GameOver();
        }
        else
        {
            StartCoroutine(BombFlash());
        }
    }

    private void GameOver()
    {
        isGameOver = true;

        if (spawner != null)
            spawner.enabled = false;

        SetBladesEnabled(false);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);

            if (gameOverScoreText != null)
                gameOverScoreText.text =
                    "Score: " + score;
        }

        StartCoroutine(SlowDown());
    }

    private IEnumerator SlowDown()
    {
        float elapsed = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            float t = Mathf.Clamp01(elapsed / duration);

            Time.timeScale =
                Mathf.Lerp(1f, 0.001f, t);

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        Time.timeScale = 0.001f;
    }

    private IEnumerator BombFlash()
    {
        isBombFlashing = true;

        if (spawner != null)
            spawner.enabled = false;

        SetBladesEnabled(false);

        float elapsed = 0f;
        float duration = 0.3f;

        while (elapsed < duration)
        {
            float t = Mathf.Clamp01(elapsed / duration);

            if (fadeimage != null)
            {
                fadeimage.color = Color.Lerp(
                    Color.clear,
                    new Color(1f, 0f, 0f, 0.3f),
                    t);
            }

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        yield return new WaitForSecondsRealtime(0.2f);

        elapsed = 0f;

        while (elapsed < duration)
        {
            float t = Mathf.Clamp01(elapsed / duration);

            if (fadeimage != null)
            {
                fadeimage.color = Color.Lerp(
                    new Color(1f, 0f, 0f, 0.3f),
                    Color.clear,
                    t);
            }

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        if (fadeimage != null)
            fadeimage.color = Color.clear;

        isBombFlashing = false;

        if (!isGameOver)
        {
            if (spawner != null)
                spawner.enabled = true;

            SetBladesEnabled(true);
        }
    }

    public void OnPlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }

    public void OnMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
