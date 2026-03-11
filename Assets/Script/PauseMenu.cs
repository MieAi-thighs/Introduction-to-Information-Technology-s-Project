using UnityEngine;
using UnityEngine.SceneManagement;
public class PauseMenu : MonoBehaviour
{
    [SerializeField] CanvasGroup pauseMenu;
    public GameObject gameOverSrceen;
    public static bool isPaused = false;
    void Start()
    {
        pauseMenu.alpha = 0f;
        pauseMenu.interactable = false;
        pauseMenu.blocksRaycasts = false;
    }
    // Update is called once per frame
    void Update()
    {
        if (gameOverSrceen != null && gameOverSrceen.activeSelf) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Esc pressed!");
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }
    public void Resume()
    {
        pauseMenu.alpha = 0f;
        pauseMenu.interactable = false;
        pauseMenu.blocksRaycasts = false;
        Time.timeScale = 1f;
        isPaused = false;
    }
    public void Pause()
    {
        pauseMenu.alpha = 1.0f;
        pauseMenu.interactable = true;
        pauseMenu.blocksRaycasts = true;
        Time.timeScale = 0f;
        isPaused = true;
    }
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f;
    }
    public void Home()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
