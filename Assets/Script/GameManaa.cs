using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameManaa : MonoBehaviour
{
    AudioManager audioManager;
    public static GameManaa Instance { get; private set; }
    public Ghosts[] ghosts;
    public MikuMan mikuMan;
    public Transform pellets;
    public int ghostMutiplier { get; private set; } = 1;
    public int score { get; private set; } = 0;
    public int lives { get; private set; } = 3;
    public GameObject gameOverScreen;
    public Text scoreText;
    public Text livesText;
    public Text highScore;
    private void Awake()
    {
        if (Instance != null)
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
    private void Start()
    {
        newGame();
        highScore.text = PlayerPrefs.GetInt("HIGH SCORE", 0).ToString();
    }
    private void Update()
    {
        if (lives <= 0 && Input.anyKeyDown)
        {
            newGame();
        }
    }
    public void newGame()
    {
        gameOverScreen.SetActive(false);
        setScore(0);
        setSLives(3);
        newRound();
    }
    private void setScore(int score)
    {
        this.score = score;
        scoreText.text = score.ToString();
        if (score > PlayerPrefs.GetInt("HIGH SCORE", 0))
        {
            PlayerPrefs.SetInt("HIGH SCORE", score);
            highScore.text = score.ToString();
        }
    }
    private void setSLives(int lives)
    {
        this.lives = lives;
        livesText.text = lives.ToString();
    }
    private void newRound()
    {
        resetGhostMultiplier();
        foreach (Transform pellet in pellets)
        {
            pellet.gameObject.SetActive(true);
        }
        resetState();
    }
    private void resetState()
    {
        resetGhostMultiplier();
        for (int i = 0; i < ghosts.Length; i++)
        {
            ghosts[i].resetState();
        }
        mikuMan.resetState();
    }
    private void gameOver()
    {
        gameOverScreen.SetActive(true);
        for (int i = 0; i < ghosts.Length; i++)
        {
            ghosts[i].gameObject.SetActive(false);
        }
        mikuMan.gameObject.SetActive(false);
    }
    public void ghostEaten(Ghosts ghosts)
    {
        int points = ghosts.points * ghostMutiplier;
        setScore(score + points);
        ghostMutiplier++;
    }
    public void mikuManEaten()
    {
        mikuMan.gameObject.SetActive(false);
        setSLives(lives - 1);
        if (lives > 0)
        {
            Invoke(nameof(resetState), 3.0f);
        }
        else
        {
            gameOver();
        }
    }
    public void onionEaten(GreenOnion greenOnion)
    {
        greenOnion.gameObject.SetActive(false);
        setScore(score + greenOnion.points);

        if (!remainingPellet())
        {
            mikuMan.gameObject.SetActive(false);
            Invoke(nameof(newRound), 3.0f);
        }
    }

    public void mikuEaten(Mikunoatama mikuHead)
    {
        for (int i = 0; i < ghosts.Length; i++)
        {
            ghosts[i].frightened.Enable(mikuHead.duration);
        }
        onionEaten(mikuHead);
        CancelInvoke(nameof(resetGhostMultiplier));
        Invoke(nameof(resetGhostMultiplier), mikuHead.duration);
    }
    private bool remainingPellet()
    {
        foreach (Transform pellet in pellets)
        {
            if (pellet.gameObject.activeSelf)
            {
                return true;
            }
        }
        return false;
    }
    private void resetGhostMultiplier()
    {
        ghostMutiplier = 1;
    }
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
