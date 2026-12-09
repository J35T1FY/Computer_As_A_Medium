
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public GameObject player;
    public GameObject gameOverUI;
    public GameObject tryHarderUI;
    public GameObject stopThatUI;

    public SwitchScene switchSceneScript;

    private bool isGameOver = false;
    private bool isWarning = false;

    // Cotton Candy Collection
    public int totalCottonCandy = 10;
    private int collectedCottonCandy = 0;

    public TMP_Text cottonCandyTracker;
    public GameObject gameCompleteUI;

    private bool isGameComplete = false;

    void Start()
    {
        gameCompleteUI.SetActive(false);
        UpdateCottonCandyTracker();
    }

    void Update()
    {
        GameEnd();

        if (!isWarning)
                
        {
            StartCoroutine(Warning());
        }
    }

    IEnumerator Warning()
    {
        if (playerHealth.health == 50 && !isWarning)
        {
            isWarning = true;
            stopThatUI.SetActive(true);

            yield return new WaitForSeconds(3f);

            stopThatUI.SetActive(false);
            isWarning = false;
        }
    }

    void GameEnd()
    {
        if (playerHealth.health <= 0 && isGameOver == false)
        {
            isGameOver = true;
            StartCoroutine(BeforeEnd());
        }
    }

    IEnumerator BeforeEnd()
    {
        playerHealth.healthText.text = "Health: 0";

        player.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;

        tryHarderUI.SetActive(true);

        yield return new WaitForSeconds(3f);

        tryHarderUI.SetActive(false);
        gameOverUI.SetActive(true);
        switchSceneScript.SwitchScenes();
    }

    // Cotton Candy Collection System
    public void CollectCottonCandy()
    {
        if (isGameComplete || isGameOver)
            return;

        collectedCottonCandy++;

        UpdateCottonCandyTracker();

        if (collectedCottonCandy >= totalCottonCandy)
        {
            StartCoroutine(GameComplete());
        }
    }

    void UpdateCottonCandyTracker()
    {
        cottonCandyTracker.text =
            "Cotton Candy: " + collectedCottonCandy +
            "/" + totalCottonCandy;
    }

    IEnumerator GameComplete()
    {
        isGameComplete = true;

           
        gameCompleteUI.SetActive(true);

        yield return null;

        Time.timeScale = 0f;
    }
    // Restart Game
    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    // Quit Game
    public void QuitGame()
    {
        Application.Quit();
    }
}