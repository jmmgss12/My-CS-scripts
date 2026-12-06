using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.SceneManagement;

public class trap : MonoBehaviour
{
    public string sceneName;
    public void OnTriggerEnter()
    {
        EditorSceneManager.LoadScene(sceneName);
    }
}
