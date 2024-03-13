using System.Collections.Generic;
using UnityEngine;

public class SceneGraphManager : MonoBehaviour
{
    // 存储场景中所有"scene"标签对象的列表
    private List<GameObject> sceneObjects = new List<GameObject>();

    // 存储图的字典，键为GameObject的实例，值为相邻的路点GameObject的列表
    private Dictionary<GameObject, List<GameObject>> graph = new Dictionary<GameObject, List<GameObject>>();

    void Start()
    {
        // 在游戏开始时寻找所有"scene"标签的对象
        FindSceneObjects();
        // 构建图
        BuildGraph();
        Debug.Log("Graph built");
    }

    void FindSceneObjects()
    {
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("scene"))
        {
            sceneObjects.Add(obj);
        }
    }

   void BuildGraph()
{
    // 清理图，以免重复构建
    graph.Clear();

    // 为每个场景对象创建图节点
    foreach (GameObject sceneObj in sceneObjects)
    {
        if (!graph.ContainsKey(sceneObj))
        {
            graph.Add(sceneObj, new List<GameObject>());
        }

        // 查找并连接同场景下的所有sibling节点
        if (sceneObj.transform.parent != null)
        {
            List<GameObject> siblings = new List<GameObject>(); // 存储当前sceneObj的所有siblings
            foreach (Transform siblingTransform in sceneObj.transform.parent)
            {
                GameObject sibling = siblingTransform.gameObject;
                if (sibling != sceneObj)
                {
                    siblings.Add(sibling); // 添加到siblings列表，但排除自己
                }
            }

            // 现在siblings列表包含了所有同级节点（不包括sceneObj自身）
            // 接下来为sceneObj建立与这些siblings的连接
            foreach (GameObject sibling in siblings)
            {
                // 首先，确保graph中有sibling这个键
                if (!graph.ContainsKey(sibling))
                {
                    graph.Add(sibling, new List<GameObject>());
                }

                // 为sceneObj添加所有siblings作为邻居
                if (!graph[sceneObj].Contains(sibling))
                {
                    graph[sceneObj].Add(sibling);
                }
                
                // 也为每个sibling添加sceneObj作为邻居，确保全连接
                if (!graph[sibling].Contains(sceneObj))
                {
                    graph[sibling].Add(sceneObj);
                }

                // 接下来确保所有siblings之间互相连接
                foreach (GameObject otherSibling in siblings)
                {
                    if (sibling != otherSibling && !graph[sibling].Contains(otherSibling))
                    {
                        graph[sibling].Add(otherSibling);
                    }
                }
            }
        }
    }

    // 处理带有Teleporter的节点到不带Teleporter的同名节点的连接
    foreach (var node in graph.Keys)
    {
        Teleporter nodeTeleporter = node.GetComponent<Teleporter>();
        if (nodeTeleporter != null) // 当前节点有Teleporter组件
        {
            foreach (var targetNode in graph.Keys)
            {
                Teleporter targetTeleporter = targetNode.GetComponent<Teleporter>();
                if (node.name=="警局入口"&&targetNode.name=="警局入口")
                {
                    Debug.Log("警局入口");
                }
                if (node.name == targetNode.name && targetTeleporter == null && !graph[node].Contains(targetNode))
                {
                    // 从带有Teleporter的节点到不带Teleporter的同名节点建立连接
                    graph[node].Add(targetNode);
                }
            }
        }
    }
}

    public List<GameObject> FindPath(GameObject start, GameObject end)
    {
        // 使用BFS算法查找最短路径
        Queue<List<GameObject>> queue = new Queue<List<GameObject>>();
        HashSet<GameObject> visited = new HashSet<GameObject>();
        queue.Enqueue(new List<GameObject> { start });

        while (queue.Count > 0)
        {
            List<GameObject> path = queue.Dequeue();
            GameObject currentNode = path[path.Count - 1];

            if (currentNode == end)
            {
                return path;
            }

            visited.Add(currentNode);

            foreach (GameObject neighbor in graph[currentNode])
            {
                if (!visited.Contains(neighbor))
                {
                    List<GameObject> newPath = new List<GameObject>(path) { neighbor };
                    queue.Enqueue(newPath);
                }
            }
        }

        return new List<GameObject>(); // 如果没有找到路径，返回空列表
    }
}
