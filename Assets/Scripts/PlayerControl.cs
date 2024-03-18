using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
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
    public Inventory bag;
    public InventoryManager inventoryManager;

    bool isBagOpen;

    //starting right direction 
    [HideInInspector] public Vector2 lookDirection = new Vector2(0, 0);
    private Vector2 pre_position = new Vector2(0, 0);
    Vector2 moveV;
    float anim_x;
    float anim_y;
    private float pre_animx;
    private float pre_animy;
    PlayerKey plk;

    public Animator anim;

    private void MovePlayer()
    {
        Vector2 position = transform.position;
        moveV = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        moveV.Normalize();
        position.x += moveV.x * speed * Time.deltaTime;
        position.y += moveV.y * speed * Time.deltaTime;
        transform.position = position;
                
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
    

    private void Start()
    {
        if (anim == null) anim = GetComponent<Animator>();
        plk = FindObjectOfType<PlayerKey>();
        lookDirection = new Vector2(0, 0);
        pre_position = transform.position;
        if (anim) anim.SetInteger("moveType", 1);
        if (nameTxt) nameTxt.text = gameObject.name;
    }

    private void Update()
    {
        if (isPlayer)
        {
            if (!plk.isPaused)
            {
                // 监听方向键
                MovePlayer();

                // 监听鼠标左键点击事件
                if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject() &&
                    bag.GetItems().Count > 0)
                {
                    inventoryManager.UseItem(bag.GetItemById(0));
                }

                // 监听键盘G键，用于丢弃物品
                if (Input.GetKeyDown(KeyCode.G))
                {
                    // 丢弃第一个物品
                    inventoryManager.DropItem();
                }
            }
        }
    }
}