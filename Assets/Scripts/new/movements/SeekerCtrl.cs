using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeekerCtrl : MonoBehaviour
{
    [DisplayOnly]
    public List<Anchor> anchors;
    public Speaker speaker;
    [DisplayOnly]
    public Transform target;
    public bool new_target_flag;

    public AIPath aipath;
    public AIDestinationSetter destSetter;

    private bool getHit=false;
    private Vector3 turn_axis;

    void Start()
    {
        Anchor[] components = FindObjectsOfType<Anchor>();
        foreach(Anchor cp in components)
        {
            anchors.Add(cp);
        }
        if(!destSetter) destSetter = gameObject.GetComponent<AIDestinationSetter>();
        if (!aipath) aipath = gameObject.GetComponent<AIPath>();
    }

    // Update is called once per frame
    void Update()
    {
        if (speaker.action != "对话" && speaker.action != "chat" && getHit)//被碰
        {
            //getHit = Slow_Trans2D(2f, -(vect + transform.right));
            getHit = Slow_Rotate2D(turn_axis, 60f, 0.6f);//若还没移动完则继续
        }
        if (speaker.flag_GetAction)
        {
            if (speaker.action == "前往" || speaker.action == "move" || speaker.action == "mov" || speaker.action == "对话" || speaker.action == "chat")//移动
            {
                bool newobj = (!destSetter.target || speaker.actionObject != destSetter.target.gameObject.name);
                if (newobj)
                {
                    aipath.isStopped = false;
                    foreach (Anchor anchor in anchors)
                    {
                        if (anchor != null && anchor.name == speaker.actionObject)
                        {
                            destSetter.target = anchor.realPoint.transform;//找到anchor
                            this.target = anchor.realPoint.transform;
                            this.new_target_flag = true;
                        }
                    }
                    //speaker.wanaChat = false;//暂时，保证在移动中不会由于碰撞生成动态房间
                }

            }
            else if(speaker.action == "")
            {
                destSetter.target = null;
                this.target = null;
                aipath.isStopped = true;
                //speaker.wanaChat = true;//暂时
            } 
        }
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
    bool Slow_Trans2D(float len, Vector3 way)
    {
        backspeed = len_speed_rate * (len - len_sum);//前面的2控制速度大小
        len_sum += backspeed * Time.deltaTime;
        if (len_sum < 0.8f * len)
        {
            //if (this_info.HP_slider.value > 0) way = new Vector3(way.x, 0, way.z);
            //else way = new Vector3(way.x, way.y / 2, way.z);
            way = new Vector3(way.x, way.y, 0);
            way.Normalize();
            transform.Translate(way * backspeed * Time.deltaTime, Space.World);
            //navMeshAgent.velocity = new Vector3(0, 0, 0);
            return true;
        }
        else
        {
            len_sum = 0;
            backspeed = 0;
            return false;
        }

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
}
