using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackCtrl : MonoBehaviour
{
    public Animator anim;
    public bool isPlayer;
    public Speaker speaker;
    public CircleCollider2D attackTtigger;
    [Range(0.0f, 1.0f)]
    public float missProb=0.5f;
    
    [DisplayOnly]
    public string animState;
    
    [DisplayOnly]
    public bool anim_attacking;//可能变private
    [DisplayOnly]
    public string speaker_pre_action;

    //[DisplayOnly]//temp
    public GameObject targetObj;
    [DisplayOnly]
    public bool willHit;
    [DisplayOnly]
    public bool inRadius;
    [DisplayOnly]//temp
    public float attackRadius;
    [DisplayOnly]//temp
    public float dis;
    
    string animation_name;
    bool hit_checked;
    bool finish_an_attack;
    bool successful_attack;
    PlayerKey plk;

    private void Awake()
    {
        animation_name = "attack";
        hit_checked = false;
        finish_an_attack = false;
        if (attackTtigger)
        {
            Vector3 scale = attackTtigger.transform.lossyScale; //区别于localScale，这是考虑父物体后的
            attackRadius = attackTtigger.radius* Mathf.Max(scale.x, scale.y, scale.z);
        }
        else attackRadius = 3f;
        plk = FindObjectOfType<PlayerKey>();
    }

    private void Start()
    {
        if(speaker) speaker_pre_action = speaker.action;
    }

    public void Update()
    {
        if (isPlayer && !plk.isPaused) //玩家控制且没在对话
        {
            if (Input.GetKeyDown(KeyCode.K) || Input.GetMouseButtonDown(0))
            {
                Debug.Log("玩家攻击");
                //anim.SetTrigger(animation_name);
            }
        }
        else if(speaker) //读取speaker
        {
            if(speaker.flag_GetAction || speaker_pre_action != speaker.action)
            {
                if(speaker.action == "attack" || speaker.action == "攻击")
                {
                    targetObj = GameObject.Find(speaker.actionObject);
                    //anim.SetTrigger(animation_name);
                }
            }
            speaker_pre_action = speaker.action;
        }
        anim_attacking = anim.GetCurrentAnimatorStateInfo(0).IsName("attack");
        if (anim_attacking) //动作正在攻击
        {
            finish_an_attack = true;
            if (targetObj)
            {
                dis = Vector3.Distance(transform.position, targetObj.transform.position); //确定，其即为世界坐标系
                inRadius = dis < attackRadius;
            }
            if (!hit_checked)
            {
                if (!willHit && Random.Range(0.0f, 1.0f) > missProb)
                {
                    willHit = true;
                }
                hit_checked = true;
            }
            if (!successful_attack)//本次攻击还没有成功
            {
                if (targetObj && inRadius && willHit)
                {
                    SimpleInfo sif = targetObj.GetComponent<SimpleInfo>();
                    if (sif)
                    {
                        GameObject body = Instantiate(sif.body, sif.body.transform.position,sif.body.transform.rotation);
                        body.SetActive(true);
                        body.name = $"{targetObj.name}的尸体";
                    }
                    Destroy(targetObj);
                    animState = "successful_attack";
                    successful_attack = true;
                }
                else if (!targetObj)
                {
                    animState = "no_this_target";
                    successful_attack = false;
                }
                else if (!inRadius)
                {
                    animState = "target_too_far";
                    successful_attack = false;
                }
                else
                {
                    animState = "attack_miss";
                    successful_attack = false;
                }
            }
        }
        else if(finish_an_attack)
        {
            if(successful_attack) speaker.actionStatus = "done";
            else speaker.actionStatus = "fail";
            speaker.actionFeedback = animState;
            finish_an_attack = false;
            hit_checked = false;
            willHit = false;
            inRadius = false;
            successful_attack = false;
            animState = "";
        }
    }
}
