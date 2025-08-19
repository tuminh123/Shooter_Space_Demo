using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameSceneManager 
{
    public enum SceneType
    {
        MainMenu,
        GameScene,
    }

    public static void Load(SceneType scene)
    {
        string sceneName = scene.ToString();
        SceneManager.LoadScene(sceneName);
    }
}
