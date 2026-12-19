using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [Header("GM Settings")]
    public static GameManager Instance;

    [Header("UI Settings")]
    public Health playerHealth;
    public GameObject pausePanel;
    public GameObject losePanel;
    public GameObject winPanel;

    public bool winableScene = true;


    [Header("Input Settings")]
    public InputActionReference pauseAction;

    private void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (losePanel.activeSelf || winPanel.activeSelf)
        {
            return;
        }

        if (pauseAction.action.triggered && !pausePanel.activeSelf)
        {
            PauseMenu(true);
        }
        else if (pauseAction.action.triggered && pausePanel.activeSelf)
        {
            PauseMenu(false);
        }

        if (FindObjectsByType<EnemyTarget>().Length == 0 && winableScene)
        {
            WinGame();
        }    
    }

// If Engage is true, the pause menu will be displayed, else it will disengage, or SetInactive.
    public void PauseMenu(bool Engage)
    {
        pausePanel.SetActive(Engage);

        //Autocomplete created this, curious use of code I'm definetly going to remember.
        //Reused it with the timeScale after understanding it.
        Cursor.lockState = Engage ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = Engage;

        //      Engage PauseMenu?(yes/no)
        Time.timeScale = Engage ? 0f : 1f;
    }

    public void GameOver()
    {
        losePanel.SetActive(true);
    
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    public void WinGame()
    {
        winPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }



    //Restart Button Function
    public void Restart()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    //Quit Button Function
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}