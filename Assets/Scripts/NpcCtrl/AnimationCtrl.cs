using UnityEngine;
using UnityEngine.UI;

public class AnimationCtrl : MonoBehaviour
{
    public Animator anim; // 控制NPC动画的Animator组件
    public Text nameTxt;
    private Vector2 previousPosition; // 上一帧的位置
    private Vector2 currentPosition; // 当前帧的位置
    [DisplayOnly] public Vector2 lookDirection; // NPC的朝向

    private void Start()
    {
        if (anim == null) anim = GetComponent<Animator>();
        currentPosition = transform.position; // 初始化当前位置
        previousPosition = currentPosition; // 同步上一帧的位置
        lookDirection = new Vector2(0, 0); // 初始化NPC朝向
        if (anim) anim.SetInteger("moveType", 1);
        if (nameTxt) nameTxt.text = gameObject.name;
    }

    private void Update()
    {
        currentPosition = transform.position; // 更新当前位置
        Vector2 moveValue = currentPosition - previousPosition; // 计算移动方向
        moveValue = moveValue.normalized;

        if (moveValue != lookDirection) // 如果NPC正在移动
        {
            lookDirection = moveValue; // 更新NPC朝向
            anim.SetFloat("moveX", Mathf.Lerp(anim.GetFloat("moveX"), lookDirection.x, Time.deltaTime * 5)); // 平滑过渡X方向
            anim.SetFloat("moveY", Mathf.Lerp(anim.GetFloat("moveY"), lookDirection.y, Time.deltaTime * 5)); // 平滑过渡Y方向
            anim.SetInteger("moveType", 0); // 0代表移动
        }
        else // 如果NPC没有移动
        {
            if (lookDirection.x > 0) anim.SetInteger("moveType", 4);
            if (lookDirection.x < -0.001f) anim.SetInteger("moveType", 3);
            if (lookDirection.y > 0.001f) anim.SetInteger("moveType", 2);
            if (lookDirection.y < 0) anim.SetInteger("moveType", 1);
        }

        previousPosition = currentPosition; // 为下一帧更新位置
    }
}