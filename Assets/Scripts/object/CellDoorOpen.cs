using System.Collections;
using UnityEngine;

public class CellDoorOpen : MonoBehaviour
{
    public GameObject door;
    public float door_open_time_taken = 1;
    public float door_open_angle = 90;
    public float door_last_open_time = 10;
    public AudioClip door_open_sound;
    public AudioClip door_close_sound;
    public AudioSource audioSource;

    private bool doorIsOpen = false;
    private float doorOpenTimer = 0;

    void Start()
    {
        audioSource = door.GetComponent<AudioSource>();
        // 设置开门时间为开门和关门声音中较长的一个的时长
        door_open_time_taken = Mathf.Max(door_open_sound.length, door_close_sound.length);
    }

    void Update()
    {
        if (doorIsOpen)
        {
            // 如果门已经打开，则开始计时
            doorOpenTimer += Time.deltaTime;
            if (doorOpenTimer >= door_last_open_time)
            {
                // 时间到了则关闭门
                StartCoroutine(ToggleDoor(-door_open_angle)); // 关门
                doorOpenTimer = 0; // 重置计时器
            }
        }
    }

    private IEnumerator ToggleDoor(float angle)
    {
        Quaternion startRotation = door.transform.rotation;
        Quaternion endRotation = door.transform.rotation * Quaternion.Euler(0, angle, 0);
        float timeElapsed = 0;

        // 播放开门或关门的声音
        audioSource.clip = angle > 0 ? door_open_sound : door_close_sound;
        audioSource.Play();

        while (timeElapsed < door_open_time_taken)
        {
            door.transform.rotation = Quaternion.Lerp(startRotation, endRotation, timeElapsed / door_open_time_taken);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        door.transform.rotation = endRotation;
        doorIsOpen = angle > 0;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 检测到有Human标签的对象进入时，打开门
        if (!doorIsOpen && other.CompareTag("human")) //目前仅仅判断是否有人走进来
        {
            StartCoroutine(ToggleDoor(door_open_angle)); // 开门,
            doorIsOpen = true; // 标记门已经打开
            doorOpenTimer = 0; // 重置计时器
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // 这里可以添加人物离开触发区域后的逻辑，例如立即关闭门
        // 注意，这可能需要调整逻辑以避免与自动关闭冲突
    }
}
