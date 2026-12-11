using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [Header("錢幣 Prefab")]
    public GameObject goldCoin;
    public GameObject silverCoin;
    public GameObject copperCoin;

    [Header("生成位置")]
    public float minX = -7f;
    public float maxX = 7f;
    public float spawnY = 9f;
    public float spawnZ = -4f;

    [Header("生成間隔")]
    [Min(0.01f)]
    public float spawnInterval = 0.6f;

    [Header("隨機掉落速度")]
    public float minFallSpeed = 3f;
    public float maxFallSpeed = 6f;

    [Header("生成機率權重")]
    [Min(0)] public float goldRate = 15f;
    [Min(0)] public float silverRate = 35f;
    [Min(0)] public float copperRate = 50f;

    private float timer = 0f;

    void Update()
    {
        // 遊戲結束後停止生成
        if (Director.Instance != null &&
            Director.Instance.IsGameOver)
        {
            return;
        }

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnCoin();
            timer = 0f;
        }
    }

    void SpawnCoin()
    {
        // 計算總機率權重
        float totalRate = goldRate + silverRate + copperRate;

        if (totalRate <= 0)
            return;

        // 隨機選擇錢幣種類
        float random = Random.value * totalRate;

        GameObject selectedCoin;

        if (goldRate > 0 &&
            random < goldRate)
        {
            selectedCoin = goldCoin;
        }
        else if (silverRate > 0 &&
                 random < goldRate + silverRate)
        {
            selectedCoin = silverCoin;
        }
        else if (copperRate > 0)
        {
            selectedCoin = copperCoin;
        }
        else
        {
            selectedCoin = silverRate > 0 ? silverCoin : goldCoin;
        }

        // 避免 Prefab 尚未設定
        if (selectedCoin == null)
            return;

        // 隨機決定 X 座標
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition = new Vector3(
            randomX, spawnY, spawnZ
        );

        // 生成錢幣
        GameObject newCoin = Instantiate(
            selectedCoin,
            spawnPosition,
            selectedCoin.transform.rotation
        );

        // 設定隨機掉落速度
        Coin coin = newCoin.GetComponent<Coin>();

        if (coin != null)
        {
            coin.fallSpeed = Random.Range(
                minFallSpeed, maxFallSpeed
            );
        }
    }
}