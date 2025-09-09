using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public static bool hasStarted;

    private int currentScore;
    private int highestScore;

    private GameObject playerRef;

    [Header("UI Elements")]
    public Canvas tutorialCanvas;
    public Canvas hudCanvas;
    public Text hudScoreText;
    public GameObject screenFlash;

    [Header("Pipe Settings")]
    public GameObject pipePrefab;
    public float spawnInterval = 1.5f;
    public float minHeight = -1f;
    public float maxHeight = 3f;
    public float pipeMoveSpeed = 2f;

    [Header("Sounds")]
    public AudioSource scoreSfx;
    public AudioSource hitSfx;
    public AudioSource deathSfx;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public Text finalScoreText;
    public Text bestScoreText;
    public Image medalImage;
    public Sprite[] medalSprites;

    void Start()
    {
        playerRef = GameObject.FindGameObjectWithTag("Player");
        hasStarted = false;
        currentScore = 0;
        highestScore = PlayerPrefs.GetInt("HighScore", 0);

        tutorialCanvas.enabled = true;
        hudCanvas.enabled = false;
        gameOverPanel.SetActive(false);

        RefreshScoreUI(0);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            BeginGame();
        }
    }

    private IEnumerator PipeSpawner()
    {
        while (true)
        {
            GameObject pipeInstance = Instantiate(pipePrefab);
            var screenPos = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, 0, 0));
            pipeInstance.transform.position = new Vector3(screenPos.x + 2f, Random.Range(minHeight, maxHeight), 0f);
            pipeInstance.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(-pipeMoveSpeed, 0f);

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    public void RefreshScoreUI(int increment)
    {
        if (increment > 0)
        {
            scoreSfx.Play();
            currentScore += increment;
        }

        if (currentScore > highestScore)
        {
            highestScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highestScore);
        }

        hudScoreText.text = currentScore.ToString();
        finalScoreText.text = currentScore.ToString();
        bestScoreText.text = highestScore.ToString();
    }

    public void BeginGame()
    {
        if (hasStarted) return;

        tutorialCanvas.enabled = false;
        hudCanvas.enabled = true;

        StartCoroutine(PipeSpawner());
        playerRef.GetComponent<PlayerScript>().ActivatePlayer();

        hasStarted = true;
    }

    public void HandleGameOver()
    {
        hitSfx.Play();
        deathSfx.PlayDelayed(0.7f);

        Destroy(Instantiate(screenFlash), 1f);

        GameObject groundObj = GameObject.FindGameObjectWithTag("Ground");
        groundObj.GetComponent<Animator>().speed = 0f;

        StopAllCoroutines();

        foreach (var pipe in GameObject.FindGameObjectsWithTag("Pipes"))
        {
            pipe.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }

        AssignMedal();
        gameOverPanel.SetActive(true);
    }

    private void AssignMedal()
    {
        if (currentScore >= highestScore * 0.75f)
            medalImage.sprite = medalSprites[3];
        else if (currentScore >= highestScore * 0.5f)
            medalImage.sprite = medalSprites[2];
        else if (currentScore >= highestScore * 0.25f)
            medalImage.sprite = medalSprites[1];
        else if (currentScore > 0)
            medalImage.sprite = medalSprites[0];
        else
            medalImage.enabled = false;
    }

    public void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(0);
    }
}
