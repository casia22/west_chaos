using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayerControl : MonoBehaviour
{
    public float speed = 5f;
    public bool isPlayer;
    public Text nameTxt;
    public Inventory bag;
    public InventoryManager inventoryManager;
    public PlayerKey plk;
    public Animator anim;
    [DisplayOnly] public Vector2 lookDirection = new Vector2(0, 0);

    private void MovePlayer()
    {
        // 按住Shift键加速
        if (Input.GetKey(KeyCode.LeftShift))
        {
            speed = 10f;
        }
        else
        {
            speed = 5f;
        }

        // 处理角色位置变化
        Vector2 position = transform.position;
        Vector2 moveValue = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        moveValue.Normalize(); // moveValue.Normalize();的含义是：如果moveValue的模长不为0，则将moveValue变为单位向量
        position.x += moveValue.x * speed * Time.deltaTime;
        position.y += moveValue.y * speed * Time.deltaTime;
        transform.position = position;

        // 处理角色移动动画
        if (moveValue.magnitude > 0.001f)
        {
            lookDirection = moveValue; // 移动则更新角色朝向
            anim.SetFloat("moveX", moveValue.x);
            anim.SetFloat("moveY", moveValue.y);
            anim.SetInteger("moveType", 0); // 0代表移动
        }
        // 处理角色静止动画
        else
        {
            if (lookDirection.x > 0) anim.SetInteger("moveType", 4);
            if (lookDirection.x < -0.001f) anim.SetInteger("moveType", 3);
            if (lookDirection.y > 0.001f) anim.SetInteger("moveType", 2);
            if (lookDirection.y < 0) anim.SetInteger("moveType", 1);
        }
    }


    private void Start()
    {
        if (anim == null) anim = GetComponent<Animator>();
        lookDirection = new Vector2(0, 0);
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