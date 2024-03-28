using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class WeaponCtrl : MonoBehaviour
{
    public GameObject bulletPrefab; // 子弹预制体
    public float bulletSpeed = 10f; // 子弹速度
    public AudioClip stuckSound;
    public Animator anim;

    public void Attack(Vector3 direction)
    {
        if (direction.y < direction.x && direction.y > -direction.x)
        {
            anim.SetTrigger("attack_right");
            // Debug.Log("attack_right");
        }

        if (direction.y > direction.x && direction.y < -direction.x)
        {
            anim.SetTrigger("attack_left");
            // Debug.Log("attack_left");
        }

        if (direction.y < direction.x && direction.y < -direction.x)
        {
            anim.SetTrigger("attack_front");
            // Debug.Log("attack_front");
        }

        if (direction.y > direction.x && direction.y > -direction.x)
        {
            anim.SetTrigger("attack_back");
            // Debug.Log("attack_back");
        }
        Debug.Log("Attack"+direction);

        // 创建子弹
        GameObject bullet = Instantiate(bulletPrefab, transform.position + direction*1.1f, Quaternion.identity);

        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        // 设置子弹速度和方向
        bulletRb.velocity = direction * bulletSpeed;

        // 根据方向计算子弹旋转角度
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bulletRb.rotation = angle - 90f;
    }

    public void WeaponStuck()
    {
        // 创建一个临时的GameObject来播放音效，以避免在子弹销毁后音效中断
        GameObject tempAudioSource = new GameObject("TempFireAudio");
        tempAudioSource.transform.position = transform.position;
        AudioSource audioSource = tempAudioSource.AddComponent<AudioSource>();
        audioSource.clip = stuckSound;
        audioSource.volume = 1.0f;
        audioSource.Play(); // 播放音效
        Destroy(tempAudioSource, stuckSound.length); // 在音效播放完毕后销毁这个临时的GameObject
    }
}