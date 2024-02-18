using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class DrownOld_ShowNew : MonoBehaviour
{
    
    public GameObject targetObject;
    [Tooltip("The observation will get the scene nearest")]
    public string targetSceneTag = "scene";
    [Range(0f, 5f)]
    public float randomBias;
    [DisplayOnly]
    public string target_scene;
    [DisplayOnly]
    public List<string> scene_distance;

    bool has_gen_scene = true;
    System.Random random = new System.Random();

    

    // Start is called before the first frame update
    void Start()
    {
        //target_scene = target_obj.scene;
        GetTargetScene();
    }

    void GetTargetScene()
    {
        if (!targetObject) return;
        GameObject[] scs = GameObject.FindGameObjectsWithTag(targetSceneTag);
        float min_distance = -1f;
        foreach (GameObject sc in scs)
        {
            float distance = Vector3.Distance(sc.transform.position, targetObject.transform.position);
            scene_distance.Add($"{sc.ToString()} to {distance.ToString()}");
            //Debug.Log($"{targetName}, {sc.name}, {distance}");
            if (min_distance < 0f || min_distance > distance)
            {
                min_distance = distance;
                target_scene = sc.name;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerControl pc = other.GetComponent<PlayerControl>();
        if (pc != null)
        {
            transportScene(pc.gameObject);
        }
    }

    private void transportScene(GameObject pc)
    {
        //SceneManager.MoveGameObjectToScene(pc,target_scene);
        if (randomBias > 0)
        {
            float delta_x = ((float)random.NextDouble() * 2f - 1f)*randomBias;
            float delta_y = ((float)random.NextDouble() * 2f - 1f)*randomBias;
            pc.transform.position = targetObject.transform.position + new Vector3(delta_x, delta_y, 0);
        }
        else
        {
            pc.transform.position = targetObject.transform.position;
        }
        Speaker sp = General.SearchChildComponent<Speaker>(pc.transform);
        if (sp) {
            sp.scene = target_scene;
            if(sp.action=="move" || sp.action == "mov")
            {
                sp.action = "";
            }
                
        }
    }
}
