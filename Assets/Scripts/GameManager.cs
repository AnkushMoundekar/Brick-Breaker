using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public LevelScriptableObject[] levels;
    public GameObject normalBrickPrefab;
    public GameObject specialBrickPrefab;
    public GameObject EndScreen;
    public static GameManager instance;
    public int currentLevel;
    private int lives = 3;
    public GameObject ballPrefab;
    public GameObject paddle;
    public Transform paddlePosition;
    Vector2 newscale;
    public GameObject ball;
    List<GameObject> balls = new List<GameObject>();
    Dictionary<UpgradeType, Coroutine> runningUpgrades = new Dictionary<UpgradeType, Coroutine>();
    //ball tracking variables
    public int ballCount
    {
        get;
        private set;
    }
    public int brickCount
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
            Destroy(this);
        }
        UpgradeNotifier.OnUpgradeCatch += ApplyUpgrade;
    }
    void OnDisable()
    {
        UpgradeNotifier.OnUpgradeCatch -= ApplyUpgrade;
    }
    void Start()
    {
        currentLevel = 0;
        LoadLevel(currentLevel);
        newscale = paddle.transform.localScale;
        balls.Add(ball);
    }
    
    public void BallCreated()
    {
        ballCount++;
    }
    public void HandleBallLost(GameObject ball)
    {
        balls.Remove(ball);
        ballCount--;
        if (ballCount <= 0)
        {
            lives--;
            if (lives <= 0)
            {
                UIManager.instance.SetGameOver(true);
                UIManager.instance.storeBall(ball);
                ResetUpgrade();
                BallCreated();
                ball.SetActive(false);
            }
            else
            {
                ball.GetComponent<BallActions>().SetNewBallPosition();

            }
            balls.Add(ball);
        }
        else
        {
            Destroy(ball);
        }
    }
    public void BrickDestroyed()
    {
        brickCount--;
        if (brickCount <= 0)
        {
            if (currentLevel + 1 < levels.Length)
            {
                DestroyAllBalls(balls);
                PrepareNextLevel();
                ResetUpgrade();
            }
            else
            {
                EndScreen.SetActive(true);
            }
            
        }
    }
    public void LoadLevel(int index)
    {
        if (brickCount == -1)
        {
            brickCount = 0;
        }
        int height = levels[index].heigth;
        int width = levels[index].width;
        BrickData[] brickDatas = levels[index].data;
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                BrickData brickData = brickDatas[j + i * width];
                GameObject brick = null;
                float positionX = j - 7;
                float positionY = 7 - i * 0.5f;
                Vector2 position = new Vector2(positionX, positionY);

                switch (brickData.type)
                {
                    case BrickType.Normal:
                        brick = Instantiate(normalBrickPrefab, position, Quaternion.identity);
                        brickCount++;
                        break;
                    case BrickType.Special:
                        brick = Instantiate(specialBrickPrefab, position, Quaternion.identity);
                        brickCount++;
                        break;
                    case BrickType.None:
                        break;
                }
                SpriteRenderer renderer = null;
                if (brick != null)
                {
                    renderer = brick.GetComponent<SpriteRenderer>();
                }
                if (renderer != null && renderer.sprite != null)
                {
                    switch (brickData.color)
                    {
                        case BrickColor.Red:
                            renderer.color = Color.red;
                            break;
                        case BrickColor.Blue:
                            renderer.color = Color.blue;
                            break;
                        case BrickColor.Green:
                            renderer.color = Color.green;
                            break;
                        case BrickColor.Yellow:
                            renderer.color = Color.yellow;
                            break;
                        default:
                            break;
                    }
                }

            }
        }
    }
    public void ResetLives()
    {
        lives = 3;
    }
    public void NextLevel()
    {
        currentLevel++;
        ResetLives();
        LoadLevel(currentLevel);
        if (ball != null)
        {
            ball.SetActive(true);
        }
    }
    void PrepareNextLevel()
    {
        ball = Instantiate(ballPrefab, new Vector2(0, -6.5f), Quaternion.identity);
        balls.Add(ball);
        ball.GetComponent<BallActions>().paddlePosition = paddlePosition;
        ball.SetActive(false);
        UIManager.instance.SetLevelCleared(true);
        UIManager.instance.storeBall(ball);
    }
    void DestroyAllBalls(List<GameObject> bal)
    {
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");
        foreach (GameObject ball in balls)
        {
            Destroy(ball);
            ballCount--;
        }
        for (int i = bal.Count - 1; i > -1; i--)
        {
            bal.RemoveAt(i);
        }
    }

    private void ApplyUpgrade(Upgrades upgrade)
    {
        if (upgrade.type == UpgradeType.Multiply)
        {
            MultiplyUpgrade();
        }
        else
        {
            if (runningUpgrades.ContainsKey(upgrade.type) && runningUpgrades[upgrade.type] != null)
            {
                StopCoroutine(runningUpgrades[upgrade.type]);
            }
            Coroutine co = StartCoroutine(HandleUpgrade(upgrade));
            runningUpgrades[upgrade.type] = co;
        }




    }
    IEnumerator HandleUpgrade(Upgrades upgrade)
    {
        switch (upgrade.type)
        {
            case UpgradeType.Length:
                Vector2 temp = newscale;
                temp.x = newscale.x * upgrade.paddleLengthMultiplier;
                paddle.transform.localScale = temp;
                break;
            case UpgradeType.Speed:
                foreach (GameObject b in balls)
                {
                    b.GetComponent<BallActions>().speed = b.GetComponent<BallActions>().originalspeed * upgrade.ballSpeed;
                }
                break;
        }
        yield return new WaitForSeconds(upgrade.duration);

        switch (upgrade.type)
        {
            case UpgradeType.Length:
                paddle.transform.localScale = newscale;
                break;
            case UpgradeType.Speed:
                foreach (GameObject b in balls)
                {
                    b.GetComponent<BallActions>().speed = b.GetComponent<BallActions>().originalspeed;
                }

                break;
        }
    }
    void MultiplyUpgrade()
    {
        GameObject ball1, ball2, ball3;
        ball1 = Instantiate(ballPrefab, paddlePosition.position, Quaternion.identity);
        ball1.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(1, 1).normalized * ball1.GetComponent<BallActions>().speed;
        ball1.GetComponent<BallActions>().SetPaddlePos(paddlePosition);
        ball2 = Instantiate(ballPrefab, paddlePosition.position, Quaternion.identity);
        ball2.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(-1, 1).normalized * ball1.GetComponent<BallActions>().speed;
        ball2.GetComponent<BallActions>().SetPaddlePos(paddlePosition);
        ball3 = Instantiate(ballPrefab, paddlePosition.position, Quaternion.identity);
        ball3.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, 1).normalized * ball1.GetComponent<BallActions>().speed;
        ball3.GetComponent<BallActions>().SetPaddlePos(paddlePosition);
        balls.Add(ball1);
        balls.Add(ball2);
        balls.Add(ball3);
    }
    //To do reset the upgrade if gameover or level cleared
    void ResetUpgrade()
    {
        DestroyUnusedUpgrades();
        paddle.transform.localScale = newscale;
        // ball.GetComponent<BallActions>().speed = ball.GetComponent<BallActions>().originalspeed;  
    }
    void DestroyUnusedUpgrades()
    {
        GameObject[] upgrades = GameObject.FindGameObjectsWithTag("Upgrade");
        foreach (GameObject u in upgrades)
        {
            Destroy(u);
        }
    }
}
