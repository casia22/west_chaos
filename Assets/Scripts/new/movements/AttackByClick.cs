using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackByClick : MonoBehaviour
{
    public GameObject bulletPrefab; // 子弹预制体
    public float bulletSpeed = 10f; // 子弹速度

    PlayerKey plk;

    private void Awake()
    {
        plk = FindAnyObjectByType<PlayerKey>();
    }

    void Update()
    {
        // 检测鼠标点击
        if (!plk.isPaused && Input.GetMouseButtonDown(0))
        {
            // 获取鼠标点击位置
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = 0f;

            // 创建子弹
            GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);

            // 计算子弹方向
            Vector3 direction = (mousePosition - transform.position).normalized;

            Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
            // 设置子弹速度和方向
            bulletRb.velocity = direction * bulletSpeed;

            // 计算子弹的旋转角度并应用
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            bulletRb.rotation = angle-90f;
        }
    }
}
