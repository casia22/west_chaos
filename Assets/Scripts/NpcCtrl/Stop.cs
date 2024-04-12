using UnityEngine;

public class Stop : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 尝试从碰撞的游戏对象上获取SeekerCtrl组件
        SeekerCtrl seekerCtrl = other.gameObject.GetComponent<SeekerCtrl>();
        
        // 如果找到了SeekerCtrl组件，则调用其Stop方法
        if (seekerCtrl != null)
        {
            seekerCtrl.stop();
        }
    }
}