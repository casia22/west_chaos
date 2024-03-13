using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 我希望只设置一个类，专门用来存储场景信息，不引用MonoBehaviour，但仍希望能够在Unity编辑器中看到它，并被其他脚本引用。我该怎么做？
// 你可以创建一个继承自ScriptableObject的类，这样它就可以在Unity编辑器中被创建和编辑。然后，你可以在其他脚本中引用这个类的实例。
// 这样，你就可以在Unity编辑器中创建一个新的SceneInfo对象，并在其他脚本中引用它。


public class SceneInfo : MonoBehaviour
{
    
}
