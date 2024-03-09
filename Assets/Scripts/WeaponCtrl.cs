using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponCtrl: MonoBehaviour
{
    public GameObject bulletPrefab; // 子弹预制体
    public float bulletSpeed = 10f; // 子弹速度
    public AudioSource shotSound; // 出厂音效
    public Animator anim;
    
    public void Attack(Vector3 direction)
    {
        
        if (direction.y < direction.x && direction.y > -direction.x)
        {
            anim.SetTrigger("attack_right"); Debug.Log("attack_right");
        }
        if (direction.y > direction.x && direction.y < -direction.x)
        {
            anim.SetTrigger("attack_left"); Debug.Log("attack_left");
        }
        if (direction.y < direction.x && direction.y < -direction.x)
        {
            anim.SetTrigger("attack_front"); Debug.Log("attack_front");
        }
        if (direction.y > direction.x && direction.y > -direction.x)
        {
            anim.SetTrigger("attack_back"); Debug.Log("attack_back");
        }
        // 创建子弹
        GameObject bullet = Instantiate(bulletPrefab, transform.position + direction, Quaternion.identity);

        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        // 设置子弹速度和方向
        bulletRb.velocity = direction * bulletSpeed;

        // 根据方向计算子弹旋转角度
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bulletRb.rotation = angle - 90f;
        
        // 播放射击音效// 声音不可以停止
        if(shotSound) shotSound.Play();
        
    }
}