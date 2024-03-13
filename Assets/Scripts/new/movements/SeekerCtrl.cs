using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class SeekerCtrl : MonoBehaviour
{
    public AIPath aiPath;
    public AIDestinationSetter destSetter;
    public float arriveDistanceThreshold=1f;
    public float maxToleranceTime=50f;
    public bool keepUpAfterArrive = false;
    
    [DisplayOnly] public bool wanaMove;
    [DisplayOnly] public Transform target;
    [DisplayOnly] public string targetName="";
    [DisplayOnly] public float distance;
    [DisplayOnly] public bool isStatusUpdated;
    [DisplayOnly] public string moveStatus;
    [DisplayOnly] public string moveFeedback;
    [DisplayOnly] public float stuckTime;
    [DisplayOnly] public bool isMoving;
    [DisplayOnly] public bool isTransported;
    [DisplayOnly] public bool stuck_checking_in_execution;
    [DisplayOnly] public bool failure_checking_started;
    [DisplayOnly] public bool success_checking_started;
    [DisplayOnly] public List<GameObject> npc_path_nodes_left;
    [DisplayOnly] public List<GameObject> npc_path_nodes;
    [DisplayOnly] public bool isContinueMove= false;
    
    private float position_check_timestep=1f;
    private Vector3 last_position;
    private bool getHit=false;
    private Vector3 turn_axis;
    private float default_endReachedDistance;
    private float default_slowdownDistance;
    private float default_maxSpeed;
    private bool default_keepUpAfterArrive;
    private bool set_to_default_when_ContinueMove;

    float cac_dist2D(Transform orin, Transform target)
    {
        if(!target || !orin) return -1f;
        float x = (orin.position - target.position).x;
        float y = (orin.position - target.position).y;
        return Mathf.Sqrt(x * x + y * y);
    }
    float time_sum = 0;
    bool Slow_Rotate2D(Vector2 center, float angle, float time)
    {

        if (time_sum < time)
        {
            time_sum += Time.deltaTime;
            transform.RotateAround(center, Vector3.forward, angle * Time.deltaTime / time);
            transform.RotateAround(transform.position, Vector3.forward, -angle * Time.deltaTime / time);
            return true;
        }
        else
        {
            time_sum = 0;
            return false;
        }
    }
    
    void is_moving()
    {
        float dist = Vector3.Distance(transform.position, last_position);
        isMoving = (dist > 0.01f);
        isTransported = (dist > 10f);
        if (isMoving) stuckTime = 0f;
        else if(stuckTime<maxToleranceTime) stuckTime += position_check_timestep;
        last_position = transform.position;
    }
    
    void move_fail_by_stuck()
    {//返回失败
        if (stuckTime > 5f)
        {
            CancelInvoke("action_fail_func_long_term");//取消长期的检查失败函数
            moveStatus = "fail";
            moveFeedback = "被东西卡住了。";
            isStatusUpdated = true;
            stop();
        }
        else //错误在开始进行动作时触发该函数，则重新关闭已出发标志，让未来继续触发
        {
            stuck_checking_in_execution = false;
        }
    }
    void action_fail_long_term()
    {
        moveStatus = "fail";
        moveFeedback = "移动好久都没到。";
        isStatusUpdated = true;
        stop();
    }
    
    void action_success_func()
    {
        moveStatus = "done";
        moveFeedback = $"成功抵达了{targetName}。";
        isStatusUpdated = true;
        if (!keepUpAfterArrive) stop();
        Debug.Log($"action success *********************************");
    }
    

    void Start()
    {
        if(!destSetter) destSetter = gameObject.GetComponent<AIDestinationSetter>();
        if (!aiPath) aiPath = gameObject.GetComponent<AIPath>();
        InvokeRepeating("is_moving", position_check_timestep, position_check_timestep);
        
        stuckTime = 0f;
        last_position = transform.position;
        isStatusUpdated = false;
        isTransported = false;
        // set aipath
        aiPath.endReachedDistance = arriveDistanceThreshold;
        default_endReachedDistance = aiPath.endReachedDistance;
        default_maxSpeed = aiPath.maxSpeed;
        default_keepUpAfterArrive = keepUpAfterArrive;
        default_slowdownDistance = aiPath.slowdownDistance;
    }

    void FixedUpdate()
    {
        if (isContinueMove)
        {
            CheckArrivalAndMoveNext();
            return;
        }
        if (wanaMove && getHit)//wanaMove被外部控制，被碰
        {
            getHit = Slow_Rotate2D(turn_axis, 60f, 0.6f);//若还没移动完则继续
        }
        if (wanaMove && target) //正常行走时的状态转移控制
        {
            distance = cac_dist2D(transform, target);
            
            //卡住了：较远且不动不变5秒则变成失败状态
            if (!stuck_checking_in_execution && stuckTime > 5f && distance > arriveDistanceThreshold)
            {
                CancelInvoke("move_fail_by_stuck");
                Invoke("move_fail_by_stuck", 2 * Time.deltaTime);
                stuck_checking_in_execution = true;
            }
            
            //较近而且不变1秒则变成完成状态
            if (!success_checking_started && distance>0 && distance < arriveDistanceThreshold)
            {
                success_checking_started = true;
                CancelInvoke("action_fail_long_term");
                CancelInvoke("action_success_func"); //注释掉Invoke("action_success_func", 1f)后都不需要了
                //Invoke("action_success_func", 1f); //场景转换出问题：到了却又以为没到
                action_success_func();
            }
            
            //长期走不到就触发失败
            else if (!failure_checking_started && distance > arriveDistanceThreshold)
            {
                failure_checking_started = true; success_checking_started = false;
                CancelInvoke("action_fail_long_term");
                CancelInvoke("action_success_func");
                Invoke("action_fail_long_term", maxToleranceTime);
            }
        }
        
        if (isTransported)//进了传送门
        {
            isTransported = false;
            CancelInvoke("action_fail_long_term");
            CancelInvoke("action_success_func");
            action_success_func();
        }
    }

    public void start_moving(string target_name, Transform the_target, bool set_to_default=true)//受外部控制，强制被移动
    {
        wanaMove = true;
        if (!destSetter.target || target_name != destSetter.target.gameObject.name||the_target!=destSetter.target)//收到新物体
        {
            aiPath.isStopped = false;
            targetName = target_name;
            destSetter.target = the_target;//找到anchor
            target = the_target;
            failure_checking_started = false; success_checking_started = false; stuck_checking_in_execution = false;
            CancelInvoke("action_fail_long_term");
            CancelInvoke("action_success_func");
            moveStatus = "acting";
            stuckTime = 0f;
            if (set_to_default)
            {
                aiPath.endReachedDistance = default_endReachedDistance; //默认还原aipath预设的停止位置
                aiPath.slowdownDistance = default_slowdownDistance;
                aiPath.maxSpeed = default_maxSpeed;
                keepUpAfterArrive = default_keepUpAfterArrive;
            }
        }
    }
    // 修改start_moving_one_by_one函数以初始化npc_path_nodes_left列表，并开始移动到第一个目标
    public void start_moving_one_by_one(List<GameObject> path, bool set_to_default=false)
    {
        isContinueMove= true;
        set_to_default_when_ContinueMove = set_to_default;
        // 初始化或更新路径节点列表
        npc_path_nodes_left = new List<GameObject>(path);
        npc_path_nodes = new List<GameObject>(path);

        if (npc_path_nodes_left.Count > 0)
        {
            // 设置第一个节点为当前目标并开始移动
            GameObject firstNode = npc_path_nodes_left[0];
            start_moving(firstNode.name, firstNode.transform, set_to_default);
        }
    }
    
    
    void CheckArrivalAndMoveNext()
    {
        // 如果我们有路径节点待访问，并且当前有目标
        if (npc_path_nodes_left.Count > 0 && target is not null)
        {
            // 计算到当前目标的距离
            float distanceToCurrentTarget = Vector3.Distance(transform.position, target.position);

            // 如果target带有teleporter组件，那么交给teleporter来决定该目的地是否到达
            if (target.GetComponent<Teleporter>() is not null)
            {
                return;
            }
            
            // 非传送组件。如果距离小于到达阈值则认为已到达
            if (distanceToCurrentTarget < arriveDistanceThreshold)
            {
                // 当前目标的名字
                Debug.Log(npc_path_nodes_left[0].name);
                // 移除已到达的节点
                npc_path_nodes_left.RemoveAt(0);
                moveNext();
                
            }
        }
    }

    public void moveNext()
    {
        // 检查是否还有更多的节点要访问
        if (npc_path_nodes_left.Count > 0)
        {
            // 设置下一个节点为目标
            GameObject nextNode = npc_path_nodes_left[0];
            start_moving(nextNode.name, nextNode.transform, set_to_default_when_ContinueMove);
                    
        }
        else
        {
            // 如果没有更多节点，停止移动
            action_success_func();
            isContinueMove = false;
        }
    }
    
    public void stop()//受外部控制
    {
        destSetter.target = null;
        target = null;
        aiPath.isStopped = true;
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<SeekerCtrl>() != null)
        {
            getHit = true;
            Vector3 vect = collision.gameObject.transform.position - transform.position;
            vect.Normalize();
            turn_axis = vect + transform.position;
        }
    }

    float len_sum = 0;
    float backspeed;
    float len_speed_rate = 2;
    
}
