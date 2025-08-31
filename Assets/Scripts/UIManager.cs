using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject gameOver;
    public GameObject levelCleared;
    public static UIManager instance;
    GameObject thisball;

    public bool isgameoverActive
    {
        get;
        private set;
    }
    public bool islevelclearedActive
    {
        get;
        private set;
    }
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
    public void mainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void LoadGame()
    {
        SceneManager.LoadScene("GameScene");
    }
    public void Quit()
    {
        Application.Quit();
    }

    public void SetGameOver(bool value)
    {
        isgameoverActive = value;
        gameOver.SetActive(value);
    }
    public void SetLevelCleared(bool value)
    {
        islevelclearedActive = value;
        levelCleared.SetActive(value);
    }
    public void Replay()
    {
        SetGameOver(false);
        GameManager.instance.LoadLevel(0);//load first level
        thisball.SetActive(true);
        GameManager.instance.ResetLives();
    }
    public void storeBall(GameObject ball)
    {
        thisball = ball;
    }
    public void NextLevel()
    {
        SetLevelCleared(false);
        GameManager.instance.NextLevel();
        thisball.SetActive(true);
    }
}
