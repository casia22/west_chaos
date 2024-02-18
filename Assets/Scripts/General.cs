using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class General
{
    public static System.Random random = new System.Random();
    public static float CaDist2(Transform orin, Transform target)
    {
        return (orin.position - target.position).x + (orin.position - target.position).y;
    }

    public static string getTime(string language="e")
    {
        DateTime currentTime = DateTime.Now;
        int currentHour = currentTime.Hour;

        if (currentHour >= 0 && currentHour < 5)
        {
            if (language == "c") return "凌晨";
            else return "late at night";
        }
        else if (currentHour >= 5 && currentHour < 12)
        {
            if (language == "c") return "上午";
            else return "forenoon";
        }
        else if (currentHour >= 12 && currentHour < 14)
        {
            if (language == "c") return "中午";
            else return "noon";
        }
        else if (currentHour >= 14 && currentHour < 18)
        {
            if (language == "c") return "下午";
            else return "after noon";
        }
        else
        {
            if (language == "c") return "晚上";
            else return "night";
        }
    }

    public static T SearchChildComponent<T>(Transform parent)
    {
        T component = parent.GetComponent<T>();
        if (component != null)
        {
            return component; // Return the found component
        }

        for (int i = 0; i<parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            T childComponent = SearchChildComponent<T>(child);
            if (childComponent != null)
            {
                return childComponent; // Return the found component from the child
            }
        }

        return default(T); // Return null if component is not found
    }
}

public class DisplayOnly : PropertyAttribute
{

}
[CustomPropertyDrawer(typeof(DisplayOnly))]
public class ReadOnlyDrawer : PropertyDrawer
{
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUI.GetPropertyHeight(property, label, true);
    }
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        GUI.enabled = false;
        EditorGUI.PropertyField(position, property, label, true);
        GUI.enabled = true;
    }
}
