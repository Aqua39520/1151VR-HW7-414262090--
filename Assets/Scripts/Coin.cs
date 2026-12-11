using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("錢幣設定")]
    public int value = 1000;
    public float fallSpeed = 4f;
    public float rotateSpeed = 120f;

    [Header("銷毀位置")]
    public float destroyY = -2f;

    private bool collected = false;

    void Update()
    {
        // 向下掉落
        transform.position +=
            Vector3.down * fallSpeed * Time.deltaTime;

        // 錢幣旋轉
        transform.Rotate(
            Vector3.up,
            rotateSpeed * Time.deltaTime,
            Space.World
        );

        // 掉出遊戲區域後銷毀
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Player") && !collected)
    {
        collected = true;

        if (Director.Instance != null)
        {
            Director.Instance.AddMoney(value);
        }

        Destroy(gameObject);
    }
}
}