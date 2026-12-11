using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("移動設定")]
    public float moveSpeed = 8f;

    [Header("左右移動範圍")]
    public float minX = -7f;
    public float maxX = 7f;

    void Update()
    {
        float move = 0f;

        if (Keyboard.current == null)
            return;

        // 向左移動
        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
        {
            move -= 1f;
        }

        // 向右移動
        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
        {
            move += 1f;
        }

        Vector3 pos = transform.position;

        pos.x += move * moveSpeed * Time.deltaTime;

        // 限制角色移動範圍
        pos.x = Mathf.Clamp(pos.x, minX, maxX);

        transform.position = pos;
    }
}