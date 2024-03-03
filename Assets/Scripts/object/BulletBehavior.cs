using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    public AudioClip shotSoundClip; // 存放开火声音的引用
    public AudioClip[] turnSoundsClip; // 存放转向声音的数组
    public float turnSoundVolume = 1.0f; // 可在面板中调节的音量
    public float shotSoundVolume = 1.0f; // 音量

    private Vector2 speed;
    private Vector2 oldSpeed;

    void Start()
    {
        // 播放开火音效, 创建一个临时的GameObject来播放音效，以避免在子弹销毁后音效中断
        GameObject tempAudioSource = new GameObject("TempFireAudio");
        tempAudioSource.transform.position = transform.position;
        AudioSource audioSource = tempAudioSource.AddComponent<AudioSource>();
        audioSource.clip = shotSoundClip;
        audioSource.volume = shotSoundVolume;
        audioSource.Play(); // 播放音效
        Destroy(tempAudioSource, shotSoundClip.length); // 在音效播放完毕后销毁这个临时的GameObject
        
        
        // 获取子弹的初始速度
        speed = GetComponent<Rigidbody2D>().velocity;
        oldSpeed = speed;
    }

    void Update()
    {
        // 更新子弹的速度
        Vector2 speed = GetComponent<Rigidbody2D>().velocity;

        // 如果速度发生变化并且不为零，则播放转向声音
        if (speed != oldSpeed && speed != Vector2.zero)
        {
            PlayTurnSound();
        }
        oldSpeed = speed;
        
        // 如果速度为零，则销毁子弹
        if (speed == Vector2.zero)
        {
            Destroy(gameObject);
        }
    }
    
    void PlayTurnSound()
    {
        // 创建一个临时的GameObject来播放音效，以避免在子弹销毁后音效中断
        GameObject tempAudioSource = new GameObject("TempAudio");
        AudioSource audioSource = tempAudioSource.AddComponent<AudioSource>();
        
        // 设置音量
        audioSource.volume = turnSoundVolume;

        // 随机选择一个转向声音并播放
        int randomIndex = Random.Range(0, turnSoundsClip.Length);
        AudioClip randomSound = turnSoundsClip[randomIndex];
        audioSource.PlayOneShot(randomSound, turnSoundVolume); // 使用指定的音量播放音效

        // 在音效播放完毕后销毁这个临时的GameObject
        Destroy(tempAudioSource, randomSound.length);
    }
}