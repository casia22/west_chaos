using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Anchor : MonoBehaviour
{
    public string name = "";
    public List<GameObject> childrenObjs;
    [DisplayOnly]
    public GameObject realPoint;
    System.Random random = new System.Random();
    int randomNumber;

    
    // Start is called before the first frame update
    void Start()
    {
        if (name == "") name = gameObject.name;
        InvokeRepeating("change_child_point", 0.1f, 5f);
        realPoint = gameObject;
    }

    void change_child_point()
    {
        int n = childrenObjs.Count;
        if (n > 0)
        {
            realPoint = childrenObjs[random.Next(0, n)];
        }
    }

}
