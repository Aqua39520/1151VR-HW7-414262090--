using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Director : MonoBehaviour
{
    public static Director Instance;

    [Header("遊戲設定")]
    public float gameTime = 60f;

    [Header("遊戲 UI")]
    public TMP_Text moneyText;
    public TMP_Text timerText;

    [Header("結束畫面")]
    public GameObject gameOverPanel;
    public TMP_Text finalMoneyText;

    [Header("遊戲物件")]
    public CoinFactory coinFactory;
    public PlayerController player;

    private int money = 0;
    private float remainingTime;

    public bool IsGameOver { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        remainingTime = gameTime;
        IsGameOver = false;

        gameOverPanel.SetActive(false);

        UpdateUI();
    }

    void Update()
    {
        if (IsGameOver)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0)
        {
            remainingTime = 0;
            EndGame();
        }

        UpdateUI();
    }

    // 增加金額
    public void AddMoney(int amount)
    {
        if (IsGameOver)
            return;

        money += amount;
        UpdateUI();
    }

    // 更新畫面
    void UpdateUI()
    {
        moneyText.text = "Money : " + money.ToString("N0");

        timerText.text = "Time : " +
            Mathf.CeilToInt(remainingTime);
    }

    // 遊戲結束
    void EndGame()
    {
        IsGameOver = true;

        // 停止產生錢幣
        coinFactory.enabled = false;

        // 停止玩家移動
        player.enabled = false;

        // 清除剩餘錢幣
        Coin[] coins = FindObjectsByType<Coin>(
            FindObjectsSortMode.None
        );

        foreach (Coin coin in coins)
        {
            Destroy(coin.gameObject);
        }

        // 顯示最終金額
        finalMoneyText.text =
            "Total Money : " + money.ToString("N0");

        gameOverPanel.SetActive(true);
    }

    // 重新開始遊戲
    public void RestartGame()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}