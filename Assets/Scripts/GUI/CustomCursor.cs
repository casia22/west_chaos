using UnityEngine;

public class CustomCursor : MonoBehaviour
{
    public Texture2D defaultCursorTexture; // 默认光标纹理
    public Texture2D clickCursorTexture; // 点击时的光标纹理
    public Vector2 hotSpot = Vector2.zero; // 光标的热点

    private void Start()
    {
        // 初始化为默认光标
        Cursor.SetCursor(defaultCursorTexture, hotSpot, CursorMode.Auto);
    }

    private void Update()
    {
        // 如果鼠标左键或右键被按下
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {
            // 切换到点击时的光标
            Cursor.SetCursor(clickCursorTexture, hotSpot, CursorMode.Auto);
        }

        // 如果鼠标左键或右键被释放
        if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1))
        {
            // 切换回默认光标
            Cursor.SetCursor(defaultCursorTexture, hotSpot, CursorMode.Auto);
        }
    }
}