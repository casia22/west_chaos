using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class PlayerControl : MonoBehaviour
{
    public float speed = 5f;
    /*    // Start is called before the first frame update
        private Vector2 curpos;
        private Vector2 lastpos;*/
    public bool isPlayer;
    public Text nameTxt;
    //����ϵͳ
    public GameObject mybag;

    bool isBagOpen;

    //starting right direction 
    private Vector2 lookDirection = new Vector2(0, 0);
    private Vector2 pre_position = new Vector2(0, 0);
    Vector2 moveV;
    float anim_x;
    float anim_y;
    private float pre_animx;
    private float pre_animy;
    PlayerKey plk;

    public Animator anim;

    //redbox interaction
    [DisplayOnly]
    public bool redbox_canOpen =false;
    public bool sword_canCollect = false;
    private void Start()
    {
        if(anim==null) anim = GetComponent<Animator>();
        plk = FindObjectOfType<PlayerKey>();
        lookDirection = new Vector2(0, 0);
        pre_position = transform.position;
        if (anim) anim.SetInteger("moveType", 1);
        if(nameTxt) nameTxt.text = gameObject.name;
    }
    private void Update()
    {
        OpenMyBag();
        moveV = new Vector2(0f, 0f);
        if (!plk.isPaused)
        {
            moveV = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            moveV.Normalize();
        }
    }


    // Update is called once per frame
    private void FixedUpdate()
    {
        Vector2 position = transform.position;
        if (isPlayer)
        {
            position.x += moveV.x * speed * Time.deltaTime;
            position.y += moveV.y * speed * Time.deltaTime;
            transform.position = position;
            
            if (Input.GetKeyDown(KeyCode.E))
            {
                RaycastHit2D redbox = Physics2D.Raycast
                    (transform.position, lookDirection, 2f, LayerMask.GetMask("redbox"));
                RaycastHit2D Sword = Physics2D.Raycast
                    (transform.position, lookDirection, 2f, LayerMask.GetMask("Sword"));
                if (redbox.collider != null)
                {
                    Debug.Log("redbox");
                    redbox_canOpen = true;
                }
                if (Sword.collider != null)
                {
                    Debug.Log("Sword");
                    sword_canCollect = true;
                }
            }

        }
        //anim
        if (anim)
        {
            anim.SetFloat("moveX", lookDirection.x);
            anim.SetFloat("moveY", lookDirection.y);
        }
        
        float anim_x = (position - pre_position).x;
        float anim_y = (position - pre_position).y;
        pre_position = position;
        //Vector2 moveVector = new Vector2(anim_x, anim_y);
        if (Mathf.Abs(anim_x) > 0.001f || Mathf.Abs(anim_y) > 0.001f)
        {
            lookDirection = new Vector2(anim_x, anim_y);
            if (anim) anim.SetInteger("moveType", 0);
        }
        else if (anim)
        {
            if (pre_animx > 0) anim.SetInteger("moveType", 4);
            if (pre_animx < -0.001f) anim.SetInteger("moveType", 3);
            if (pre_animy > 0.001f) anim.SetInteger("moveType", 2);
            if (pre_animy < 0) anim.SetInteger("moveType", 1);
        }
        pre_animx = anim_x;
        pre_animy = anim_y;

    }

    void OpenMyBag()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            isBagOpen = !isBagOpen;
            mybag.SetActive(isBagOpen);
        }
    }
/*    float Speed()
    {        
        curpos = transform.position;//��ǰ��
        float _speed = (Vector3.Magnitude(curpos - lastpos) / Time.deltaTime);//����һ�����������ȥ��ǰ֡����ʱ�䡣
        lastpos = curpos;//�ѵ�ǰ�㱣����һ����
        return _speed;
    }*/


}
