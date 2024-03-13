using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class CatchDetector : MonoBehaviour
{
    [DisplayOnly] public string catchTargetName;
    [DisplayOnly] public string jailObjName;
    [DisplayOnly] public bool captured = false;
    [DisplayOnly] public bool captured2Jail = false;

    [DisplayOnly] [SerializeField] private GameObject saved_obj = null;
    [DisplayOnly] [SerializeField] private Rigidbody2D rb = null;
    [SerializeField] private RigidbodyParameters rb_parameters=new RigidbodyParameters();
    [DisplayOnly] [SerializeField] private bool isPlayer;
    //[DisplayOnly] [SerializeField] private string tag;
    
    // 创建一个用于保存刚体参数的结构体
    struct RigidbodyParameters
    {
        public float mass;
        public Vector3 velocity;
        public float angularVelocity;
        public float gravityScale;
        //创建一个变量，存储刚体的constraint
        public RigidbodyConstraints2D constraints;
        // 这里可以根据需要继续添加其他参数
    }
    
    void save_parameters(Rigidbody2D rb, ref RigidbodyParameters parameters)
    {
        parameters.mass = rb.mass;
        parameters.velocity = rb.velocity;
        parameters.angularVelocity = rb.angularVelocity;
        parameters.gravityScale = rb.gravityScale;
        parameters.constraints = rb.constraints;
    }//ref是引用传递，可以直接修改原变量的值
    void set_parameters(Rigidbody2D rb, RigidbodyParameters parameters)
    {
        rb.mass = parameters.mass;
        rb.velocity = parameters.velocity;
        rb.angularVelocity = parameters.angularVelocity;
        rb.gravityScale = parameters.gravityScale;
        rb.constraints = parameters.constraints; //主要是限制z轴旋转
    }
    
    
    //****捕获与释放****//
    private GameObject invoke_obj;
    private void be_controllable()
    {
        invoke_obj.GetComponent<PlayerControl>().isPlayer = isPlayer;
        //set the obj sr to normal
        SpriteRenderer sr = invoke_obj.GetComponentInChildren<SpriteRenderer>();
        sr.color = new Color(1f, 1f, 1f, 1);
        //begin the animation
        sr.GetComponent<Animator>().enabled = true;
    }
    public void release_all()
    {
        transform.DetachChildren();
        captured=false;
        captured2Jail=false;
    }
    private void restrict_object(GameObject obj)
    {
        saved_obj = obj;
        //tag = obj.tag;
        //obj.tag = "untagged";
        //将other.gameObject变成当前物体的子物体
        obj.transform.SetParent(transform);
        //将other.gameObject的位置设为当前物体的位置
        obj.transform.localPosition = Vector3.zero;
        Rigidbody2D temp_rb = obj.GetComponent<Rigidbody2D>();
        //save the rigidbody of the obj
        save_parameters(temp_rb, ref rb_parameters);
        PlayerControl tmp_pc = obj.GetComponent<PlayerControl>();
        isPlayer = tmp_pc.isPlayer;
        tmp_pc.isPlayer = false;
        //删除obj的刚体
        Destroy(temp_rb);
        //set the collider of the obj to trigger//这是为了避免抓住的人与其他物体发生碰撞
        obj.GetComponent<Collider2D>().isTrigger = true;
        //搜索obj的所有子物体，找到其中有SpriteRenderer的物体
        SpriteRenderer sr = obj.GetComponentInChildren<SpriteRenderer>();
        // set to gery
        sr.color = new Color(0.5f, 1f, 0.5f, 1);
        // stop animation
        sr.GetComponent<Animator>().enabled = false;
        // 更改Tag为Untagged
        obj.tag = "Untagged";
    }
    private void free_object(GameObject obj,Transform jail)
    {
        //set the position of the obj to the jail
        obj.transform.position = jail.position;
        //add the rigidbody to the obj and set the parameter of saved rb to the obj's rb
        set_parameters(obj.AddComponent<Rigidbody2D>(), rb_parameters);
        // invoke the be_controllable method with arg obj
        invoke_obj = obj;
        CancelInvoke("be_controllable");
        Invoke("be_controllable", 3f);
        //obj.tag = tag;
        //set the collider of the obj to normal
        obj.GetComponent<Collider2D>().isTrigger = false;
        //reset the catchTargetName and obj //to avoid the released object to be caught again
        catchTargetName = "";
        saved_obj = null;
        // 将tag改为human
        obj.tag = "human";
    }
    //****捕获与释放****//
    
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerControl pc = other.GetComponent<PlayerControl>();
        if (pc && catchTargetName == pc.name && !captured)
        {
            restrict_object(other.gameObject);
            captured = true;
        }

        if (captured && other.name == jailObjName)
        {
            release_all();
            free_object(saved_obj,other.transform);
            captured2Jail = true;
        }
    }
}
