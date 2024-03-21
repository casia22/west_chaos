namespace Editor
{
    using UnityEditor;
    using UnityEngine;

    public class ReplaceSprite : EditorWindow
    {
        public Sprite oldSprite;
        public Sprite newSprite;

        [MenuItem("Tools/Replace Sprite")]
        public static void ShowWindow()
        {
            GetWindow<ReplaceSprite>("Replace Sprite");
        }

        void OnGUI()
        {
            oldSprite = (Sprite)EditorGUILayout.ObjectField("Old Sprite", oldSprite, typeof(Sprite), false);
            newSprite = (Sprite)EditorGUILayout.ObjectField("New Sprite", newSprite, typeof(Sprite), false);

            if (GUILayout.Button("Replace"))
            {
                if (oldSprite != null && newSprite != null)
                {
                    ReplaceInAllScenes();
                }
            }
        }

        void ReplaceInAllScenes()
        {
            GameObject[] allObjects = (GameObject[])FindObjectsOfType(typeof(GameObject));
            foreach (GameObject obj in allObjects)
            {
                if (obj.GetComponent<SpriteRenderer>() != null)
                {
                    SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
                    if (sr.sprite == oldSprite)
                    {
                        sr.sprite = newSprite;
                        Debug.Log("Replaced Sprite in " + obj.name);
                    }
                }
            }
        }
    }
}