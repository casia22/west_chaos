using UnityEngine;
using UnityEngine.UI;

public class AnimationCtrl : MonoBehaviour
{
    public Animator anim; // 控制NPC动画的Animator组件
    public Text nameTxt;
    private Vector2 previousPosition; // 上一帧的位置
    private Vector2 currentPosition; // 当前帧的位置
    [DisplayOnly] public Vector2 lookDirection; // NPC的朝向
    [DisplayOnly] public Vector2 moveValue; // NPC的移动方向

    private void move()
    {
        lookDirection = moveValue.normalized; // 更新NPC朝向
        anim.SetFloat("moveX", Mathf.Lerp(anim.GetFloat("moveX"), lookDirection.x, Time.deltaTime * 5)); // 平滑过渡X方向
        anim.SetFloat("moveY", Mathf.Lerp(anim.GetFloat("moveY"), lookDirection.y, Time.deltaTime * 5)); // 平滑过渡Y方向
        anim.SetInteger("moveType", 0); // 0代表移动
    }


    private void stop()
    {
        if (lookDirection.x > 0) anim.SetInteger("moveType", 4); // 右
        if (lookDirection.x < -0.001f) anim.SetInteger("moveType", 3); // 左
        if (lookDirection.y > 0.001f) anim.SetInteger("moveType", 2); // 上
        if (lookDirection.y < 0) anim.SetInteger("moveType", 1); // 下
    }

    private void Start()
    {
        if (anim == null) anim = GetComponent<Animator>();
        currentPosition = transform.position; // 初始化当前位置
        previousPosition = currentPosition; // 同步上一帧的位置
        lookDirection = new Vector2(0, 0); // 初始化NPC朝向
        if (anim) anim.SetInteger("moveType", 1);
        if (nameTxt) nameTxt.text = gameObject.name;
    }

    private void FixedUpdate()
    {
        currentPosition = transform.position; // 更新当前位置
        moveValue = currentPosition - previousPosition; // 计算移动方向

        if (moveValue.magnitude > 0.001f) // 如果NPC正在移动
        {
            CancelInvoke("stop");
            move();
        }
        else // NPC静止
        {
            Invoke("stop", 0.5f);
        }


        previousPosition = currentPosition; // 为下一帧更新位置
    }
}