using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Start")]
    [SerializeField] private GameObject logo;
    [SerializeField] private GameObject playbtn;

    [Header("Score")]
    [SerializeField] private Text score;

    [Header("Game Ready")]
    [SerializeField] private GameObject gameReady;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOver;
    [SerializeField] private GameObject home;
    [SerializeField] private GameObject playAgain;
    [SerializeField] private Text gameOverScore;
    [SerializeField] private Text gameOverBestScore;

    [Header("References")]
    [SerializeField] private Player player ;
    [SerializeField] private PipeSpawn pipeSpawn;

    [Header("Camera Shake")]
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeAmount = 0.05f;

    


    private const string BEST_SCORE = "BestScore"; 

    private GameState gameState = GameState.Home;

    public GameState GameState => gameState;

    private Camera mainCamera;

    private int currentScore;


    public int CurrentScore
    {
        get => currentScore;
        set
        {
            currentScore = value;
            score.text = currentScore.ToString();
        }
    }

    public int BestScore
    {
        get => PlayerPrefs.GetInt(BEST_SCORE, 0);
        set => PlayerPrefs.SetInt(BEST_SCORE, value);
    }

    public void Awake()
    {

        if (Instance != null && Instance != this)
        {

            Destroy(gameObject);
            return;

        }
        Instance = this;
        mainCamera = Camera.main;
    }
    public void Start()
    {
        gameState = GameState.Home;
        logo.SetActive(true);
        playbtn.SetActive(true);
        gameOver.SetActive(false);
        gameReady.SetActive(false);
        score.gameObject.SetActive(false);
    }

    public void PlayButton()
    {

        gameState = GameState.GetReady;
        CurrentScore = 0;

        logo.SetActive(false);
        playbtn.SetActive(false);
        gameOver.SetActive(false);
        gameReady.SetActive(true);
        score.gameObject.SetActive(true);

    }



    public void resetGame()
    {
        gameState = GameState.GetReady;
        CurrentScore = 0;
        logo.SetActive(false);
        playbtn.SetActive(false);
        gameOver.SetActive(false);
        gameReady.SetActive(true);
        score.gameObject.SetActive(true);

        player.ResetPlayer();
        pipeSpawn.ResetSpawn();
    }


    public void homeButton()
    {
        gameState = GameState.Home;
        logo.SetActive(true);
        playbtn.SetActive(true);
        gameOver.SetActive(false);
        gameReady.SetActive(false);
        score.gameObject.SetActive(false);
        pipeSpawn.ResetSpawn();
    }
    public void GamePlay()
    {
        gameState = GameState.Playing;
        gameReady.SetActive(false);

    }



    public void GameOver()
    {

        gameState = GameState.GameOver;
        StartCoroutine(ShakeCamera());
        score.gameObject.SetActive(false);
        gameOver.SetActive(true);
        playbtn.SetActive(false);

        gameOverScore.text = CurrentScore.ToString();
        if (CurrentScore > BestScore)
        {
            BestScore = CurrentScore;

        }
        gameOverBestScore.text = BestScore.ToString();
    }

    IEnumerator ShakeCamera()
    {
       Vector3 originalPos = mainCamera.transform.position;
        float timer = 0f;

        while (timer < shakeDuration)
        {
            timer += Time.deltaTime;
            float x = Random.Range(-shakeAmount, shakeAmount);
            float y = Random.Range(-shakeAmount, shakeAmount);
            mainCamera.transform.position = originalPos + new Vector3(x,y,0);
            
            yield return null;
        }

        mainCamera.transform.position = originalPos;
    }


    public void AddScore()
    {
       if(gameState != GameState.Playing) return;

       CurrentScore++;

       AudioManager.Instance.Score();
    }


}
