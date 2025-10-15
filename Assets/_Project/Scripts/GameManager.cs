using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Blade blade;
    [SerializeField] private Spawner spawner;
    [SerializeField] private TextMeshProUGUI lifeText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI EndscoreText;
    [SerializeField] private GameObject endScreen;
    [SerializeField] private GameObject gameScreen;

    public int lifes = 3;
    public int score { get; private set; } = 0;

    private void Update()
    {
        lifeText.text = lifes.ToString();

        if (lifes <= 0)
        {
            EndGame();
        }
    }

    private void EndGame()
    {
        blade.enabled = false;
        spawner.enabled = false;
        EndscoreText.text = score.ToString();
        gameScreen.SetActive(false);
        endScreen.SetActive(true);
    }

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
        NewGame();
    }

    public void NewGame()
    {
        Time.timeScale = 1f;

        ClearScene();

        blade.enabled = true;
        spawner.enabled = true;

        score = 0;
        lifes = 3;
        scoreText.text = score.ToString();
        gameScreen.SetActive(true);
        endScreen.SetActive(false);
    }

    private void ClearScene()
    {
        Fruit[] fruits = FindObjectsOfType<Fruit>();

        foreach (Fruit fruit in fruits)
        {
            Destroy(fruit.gameObject);
        }

        Fruit[] Fruits = FindObjectsOfType<Fruit>();

        foreach (Fruit fruit in Fruits)
        {
            Destroy(fruit.gameObject);
        }
    }

    public void IncreaseScore(int points)
    {
        score += points;
        scoreText.text = score.ToString();

        float highscore = PlayerPrefs.GetFloat("highscore", 0);

        if (score > highscore)
        {
            highscore = score;
            PlayerPrefs.SetFloat("highscore", highscore);
        }
    }

}