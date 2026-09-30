

using System;
using UnityEngine.SceneManagement;

public static class SceneManagerExtension
{
    private const string LogInScene = "LogInScene";
    private const string SelectScene = "SelectScene";
    private const string GameScene = "GameScene";

    public enum SceneIndex
    {
        LogInScene,
        SelectScene,
        GameScene
    }
    
    public static void SceneChange(SceneIndex sceneIndex)
    {
        switch (sceneIndex)
        {
            case SceneIndex.GameScene:
                SceneManager.LoadScene(GameScene);
                break;
            
            case SceneIndex.LogInScene:
                SceneManager.LoadScene(LogInScene);
                break;
            
            case SceneIndex.SelectScene:
                SceneManager.LoadScene(SelectScene);
                break;
            
            default:
                throw new ArgumentOutOfRangeException(nameof(sceneIndex), sceneIndex, null);
        }
    }
}