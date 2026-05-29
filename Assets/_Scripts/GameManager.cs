using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Transform player;
    public Transform startPoint;
    public Transform spawnPoint;
    public GameObject winText;
    public GameObject introPanel;
    public GameObject winPanel;
    public bool pauseAtStart = false;
    public bool autoRestartAfterWin = false;

    private int totalFlowers = 0;
    private int collectedFlowers = 0;
    private bool spawnUnlocked = false;
    private bool hasWon = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = pauseAtStart ? 0f : 1f;
        totalFlowers = FindObjectsByType<FlowerCollect>(FindObjectsSortMode.None).Length;

        if (winText != null)
            winText.SetActive(false);

        if (winPanel != null)
            winPanel.SetActive(false);

        if (introPanel != null)
            introPanel.SetActive(pauseAtStart);
    }

    public void RegisterFlowerCollected()
    {
        if (hasWon) return;
        collectedFlowers++;
    }

    public void ActivateSpawnPoint()
    {
        spawnUnlocked = true;
    }

    public void RespawnPlayer()
    {
        if (player == null) return;

        Transform targetPoint = spawnUnlocked ? spawnPoint : startPoint;
        if (targetPoint == null) return;

        player.position = targetPoint.position;

        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb != null)
            playerRb.linearVelocity = Vector2.zero;
    }

    public void TryWin()
    {
        if (hasWon) return;
        if (collectedFlowers < totalFlowers) return;

        hasWon = true;

        StartCoroutine(FreezeThenRestart());
    }

    IEnumerator FreezeThenRestart()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(2f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void StartGame()
    {
        Time.timeScale = 1f;

        if (introPanel != null)
            introPanel.SetActive(false);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextSceneIndex);
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
