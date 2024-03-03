using UnityEngine;
using System.Collections.Generic; // 用于使用HashSet代替List

public class ConeVision : MonoBehaviour
{
    public float visionRange = 15f;
    public float visionAngle = 185f;
    public bool isShowingRay = false;
    public LayerMask targetLayer; // 设置目标层，只检测这一层的对象
    public Animator anim; // 用于获取当前的NPC朝向
    public Vector2 direction;
    public float detectionInterval = 1f; // 用户指定的检测间隔时间，默认为2秒

    private float nextDetectionTime = 0f; // 下一次执行检测的时间
    public HashSet<string> targetsInSight = new HashSet<string>(); // 使用HashSet代替List

    void Update()
    {
        if (Time.time >= nextDetectionTime)
        {
            targetsInSight.Clear(); // 清空HashSet
            DetectTargets();
            nextDetectionTime = Time.time + detectionInterval; // 更新下一次检测的时间

            // 处理targetsInSight列表，例如打印出来
            foreach (string targetName in targetsInSight)
            {
                break;
                // Debug.Log(targetName);
            }
        }
    }

    void DetectTargets()
    {
        Collider2D[] targetsInViewRadius = Physics2D.OverlapCircleAll(transform.position, visionRange, targetLayer);
        direction = anim.GetFloat("moveX") * Vector2.right + anim.GetFloat("moveY") * Vector2.up;
        if (isShowingRay)
        {
            Debug.DrawRay(transform.position, direction, Color.green);
        }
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
                    // 直接添加到HashSet中，无需去重
                    targetsInSight.Add(target.gameObject.tag + ":" + target.gameObject.name);
                }
            }
        }
    }
}
