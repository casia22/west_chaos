using UnityEngine;
using UnityEditor;

public class ChangeLayer : ScriptableObject
{
    [MenuItem("Tools/Change Selected Objects Layer")]
    static void ChangeSelectedObjectsLayer()
    {
        GameObject[] objs = Selection.gameObjects;
        string targetLayerName = "Default"; // 目标层的名称
        int layer = LayerMask.NameToLayer(targetLayerName);

        if (layer == -1)
        {
            Debug.LogError("Layer \"" + targetLayerName + "\" does not exist.");
            return;
        }

        foreach (GameObject obj in objs)
        {
            if (obj.layer == LayerMask.NameToLayer("convo")) // 检查是否为"Convo"层
            {
                obj.layer = layer;
                Debug.Log(obj.name + " has been moved to " + targetLayerName + " layer.");
            }
        }
    }
}