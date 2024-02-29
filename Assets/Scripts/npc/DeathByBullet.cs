using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;


public class DeathByBullet : MonoBehaviour
{   
    public bool isDead = false;
    // 获取DeathCount
    public GUIManager guiManager;
    // particle
    public GameObject bloodParticle;
    // get animation sub component
    public GameObject NPCSprite;
    // 如果没有初始化GUIManager则自动获取
    public AIPath aipath;
    void Awake()
    {
        if (guiManager == null)
        {
            guiManager = GameObject.Find("GUIManager").GetComponent<GUIManager>();
        }
        // 获取总NPC数量
        guiManager.totalNPCCount++;
        if (!aipath) aipath = gameObject.GetComponent<AIPath>();
    }
    
    // 检测碰撞 如果遇到碰撞则自身Destroy
    private void OnTriggerEnter2D(Collider2D other)
    {   
        if (other.gameObject.tag == "bullet")
        {   // 获取子弹速度方向
            GameObject bullet = other.gameObject;
            // 获取子弹速度方向
            Vector3 direction = bullet.GetComponent<Rigidbody2D>().velocity;
            // 子弹消失并播放粒子特效
            Destroy(bullet);
            // 播放粒子特效
            //GetComponent<ParticleSystem>().Play();
            Instantiate(bloodParticle, transform.position, Quaternion.identity);
            // Destroy the bullet
            Destroy(other.gameObject); 
            
            // if dead
            if (isDead==false)
            {
                // NPCsprite选装到子弹到来的方向
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                SpriteRenderer sr = NPCSprite.GetComponent<SpriteRenderer>();
                sr.transform.rotation = Quaternion.Euler(0, 0, angle - 90f); 
                // set to gery
                sr.color = new Color(0.5f, 0.5f, 0.5f, 1);
                // stop animation
                NPCSprite.GetComponent<Animator>().enabled = false;
                // 移除NPC的AIPath脚本 AIDestinationSetter脚本 移除SeekerCtrl脚本 移除PlayerControl脚本
                //Destroy(GetComponent<AIPath>());
                // Destroy(GetComponent<AIDestinationSetter>());
                Destroy(GetComponent<SeekerCtrl>());
                Destroy(GetComponent<PlayerControl>());
                
                isDead = true;
                aipath.isStopped = true;
                // Add death count
                guiManager.deathCount++;
            }
           
        }
    }
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
