using UnityEngine;
using System.Collections.Generic; // 用于使用List

public class ConeVision : MonoBehaviour
{
    public float visionRange = 15f;
    public float visionAngle = 185f;
    public bool isShowingRay = false;
    public LayerMask targetLayer; // 设置目标层，只检测这一层的对象
    public Animator anim; // 用于获取当前的NPC朝向
    public Vector2 direction;

    public List<string> targetsInSight = new List<string>(); // 用于存储在视线范围内的目标名称

    void Update()
    {
        targetsInSight.Clear(); // 每个更新周期开始时清空列表
        DetectTargets();
        // 可以在这里处理targetsInSight列表，例如打印出来
        foreach (string targetName in targetsInSight)
        {
            Debug.Log(targetName);
        }
    }

    private void Start()
    {
        // 如果没有animator就从父组件中获取
        //获取父组件中的Animator组件
        Animator parentAnim = transform.parent.GetComponent<Animator>();
        
        
        //if (anim == null) anim = GetComponent<Animator>();
        
    }

    void DetectTargets()
    {
        Collider2D[] targetsInViewRadius = Physics2D.OverlapCircleAll(transform.position, visionRange, targetLayer);
        direction = anim.GetFloat("moveX") * Vector2.right + anim.GetFloat("moveY") * Vector2.up;
        Debug.DrawRay(transform.position, direction, Color.green);
        foreach (Collider2D target in targetsInViewRadius)
        {
            Vector2 directionToTarget = (target.transform.position - transform.position).normalized;
            if (Vector2.Angle(direction.normalized, directionToTarget) < visionAngle / 2)
            {
                float distanceToTarget = Vector2.Distance(transform.position, target.transform.position);
                RaycastHit2D hit = Physics2D.Raycast(transform.position, directionToTarget, distanceToTarget, targetLayer);
                if (hit.collider != null)
                {
                    if (isShowingRay)
                    {
                        Debug.DrawLine(transform.position, target.transform.position, Color.red);
                    }
                    // 读取对象的tag并将目标名称添加到列表中，例： obj:物品名  person:人名
                    // 读取tag
                    string tag = target.gameObject.tag;
                    // 添加到列表
                    targetsInSight.Add(tag + ":" + target.gameObject.name);
                    
                    //targetsInSight.Add(target.gameObject.name);
                    // 去重
                    targetsInSight = new List<string>(new HashSet<string>(targetsInSight));
                    
                }
            }
        }
    }
}
