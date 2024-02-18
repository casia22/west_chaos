using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Observer : MonoBehaviour
{
    [Tooltip("The speaker component. Auto search if it is empty.")]
    public Speaker speaker;
    [Tooltip("The observation will get the scene nearest")]
    public string sceneTag = "scene";
    [Tooltip("Observer can only see objects with these tags.")]
    public List<string> agentTags;
    public List<string> itemTags;
    public List<string> locationTags;
    private Transform topParentTrans;

    private void Start()
    {
        topParentTrans = transform.root;
        if (speaker == null)
        {
            speaker = General.SearchChildComponent<Speaker>(topParentTrans);
        }
        GetCurrentScene();
    }

    void GetCurrentScene()
    {
        GameObject[] scs = GameObject.FindGameObjectsWithTag(sceneTag);
        float min_distance = -1f;
        foreach (GameObject sc in scs)
        {
            float distance = Vector3.Distance(sc.transform.position, transform.position);
            if (min_distance < 0f || min_distance > distance)
            {
                min_distance = distance;
                speaker.scene = sc.name;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.transform.IsChildOf(topParentTrans))
        {
            if (agentTags.Contains(other.gameObject.tag)) speaker.observation.people.Add(other.gameObject.name);
            else if (itemTags.Contains(other.gameObject.tag)) speaker.observation.items.Add(other.gameObject.name);
            else if (itemTags.Contains(other.gameObject.tag)) speaker.observation.locations.Add(other.gameObject.name);
        }
        
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (agentTags.Contains(other.gameObject.tag)) speaker.observation.people.Remove(other.gameObject.name);
        else if (itemTags.Contains(other.gameObject.tag)) speaker.observation.items.Remove(other.gameObject.name);
        else if (itemTags.Contains(other.gameObject.tag)) speaker.observation.locations.Remove(other.gameObject.name);
    }
}
