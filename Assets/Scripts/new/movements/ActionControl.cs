using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
 这是游戏返回给引擎的action成功与否的函数，不直接参与动作控制，而读取各个动作的状态与完成情况
*/

public class ActionControl : MonoBehaviour
{
    public Speaker speaker;
    public SeekerCtrl seekctrl;
    public float moveFinishDistanceThreshold=1f;
    public float maxToleranceTime=50f;
    public bool wakeupWhenStuck_over_StuckTime = false;
    [DisplayOnly]
    public string currentState;
    private float position_check_timestep=1f;
    [DisplayOnly]
    public float stuckTime;
    [DisplayOnly]
    public bool on_moving;
    [DisplayOnly]
    public bool transported;
    [DisplayOnly]
    public bool stuck_checking;
    [DisplayOnly]
    public bool failure_checking_started;
    [DisplayOnly]
    public bool success_checking_started;

    private Vector3 last_position;
    private string last_scene;

    float CacDist2D(Transform orin, Transform target)
    {
        float x = (orin.position - target.position).x;
        float y = (orin.position - target.position).y;
        return Mathf.Sqrt(x * x + y * y);
    }


    void OnMoving()
    {
        float dist = Vector3.Distance(transform.position, last_position);
        on_moving = (dist > 0.01f);
        transported = (speaker.scene!="" && speaker.scene!=last_scene);
        last_position = transform.position;
        last_scene = speaker.scene;
        if (on_moving) stuckTime = 0f;
        else stuckTime += position_check_timestep;
    }
    //返回失败
    void move_fail_by_stuck()
    {
        if (stuckTime > 5f)
        {
            Debug.Log($"{speaker.name} {speaker.action} {speaker.actionObject} stuck and fail ########################################");
            CancelInvoke("action_fail_func_long_term");//取消长期的检查失败函数
            speaker.actionStatus = "fail";
            speaker.actionFeedback = "被东西卡住了。";
        }
        else //错误在开始进行动作时触发该函数，则重新关闭已出发标志，让未来继续触发
        {
            stuck_checking = false;
        }
    }
    void action_fail_long_term()
    {
        speaker.actionStatus = "fail";
        speaker.actionFeedback = "移动好久都没到。";
    }
    //返回成功
    void action_success_func()
    {
        speaker.actionStatus = "done";
        speaker.actionFeedback = $"成功抵达了{speaker.actionObject}。";
        Debug.Log($"{speaker.name} {speaker.action} {speaker.actionObject} action success *********************************");
    }

    private void Start()
    {
        InvokeRepeating("OnMoving", position_check_timestep, position_check_timestep);
        stuckTime = 0f;
        last_position = transform.position;
        last_scene = speaker.scene;
        wakeupWhenStuck_over_StuckTime = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (on_moving)
        {
            stuckTime = 0f;
            //if (!speaker.inRoom) speaker.wanaChat = false;//若不是在房间里移动则暂停对话//这会影响寻路到人的chat功能
        }
        if (speaker.action == "move" || speaker.action == "mov")
        {
            if (seekctrl.target)
            {
                Transform target_transform = seekctrl.target;
                float distance = CacDist2D(transform, target_transform);
                //开始移动，重置。
                if (seekctrl.new_target_flag)
                {
                    seekctrl.new_target_flag = false;
                    failure_checking_started = false; success_checking_started = false; stuck_checking = false;
                    CancelInvoke("action_fail_long_term");
                    CancelInvoke("action_success_func");
                    speaker.actionStatus = "acting";
                    stuckTime = 0f;
                }
                //卡住了则触发失败
                if (!stuck_checking && stuckTime > 5f && distance > moveFinishDistanceThreshold)
                {
                    CancelInvoke("move_fail_by_stuck");
                    Invoke("move_fail_by_stuck", 2 * Time.deltaTime);
                    stuck_checking = true;
                }
                
                //较近而且不变1秒则变成完成状态
                if (!success_checking_started && distance < moveFinishDistanceThreshold)
                {
                    success_checking_started = true;
                    CancelInvoke("action_fail_long_term");
                    CancelInvoke("action_success_func"); //注释掉Invoke("action_success_func", 1f)后都不需要了
                    //Invoke("action_success_func", 1f); //场景转换出问题：到了却又以为没到
                    action_success_func();
                }
                //较远且不动不变5秒则变成失败状态
                else if (!failure_checking_started && distance > moveFinishDistanceThreshold)
                {
                    failure_checking_started = true; success_checking_started = false;
                    CancelInvoke("action_fail_long_term");
                    CancelInvoke("action_success_func");
                    Invoke("action_fail_long_term", maxToleranceTime);
                }
            }
        }
        //进了传送门
        if (transported)
        {
            transported = false;
            CancelInvoke("action_fail_long_term");
            CancelInvoke("action_success_func");
            action_success_func();
        }
        if (stuckTime > 5f)
        {
            speaker.wanaChat = true;//希望在房间哪里停下来就触发对话
        }
        if (stuckTime > 100f)
        {
            if(wakeupWhenStuck_over_StuckTime) speaker.needWakeUp = true;//大于500就触发对话
            stuckTime = 0f;
        }
        currentState = speaker.actionStatus;
    }

}
