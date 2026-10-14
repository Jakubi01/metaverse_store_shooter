

using System;
using UnityEngine.SceneManagement;

public static class SceneManagerExtensions
{
    private const string LogInScene = "LogInScene";
    private const string SelectScene = "SelectScene";
    private const string GameScene = "GameScene";
    private const string ShopScene = "ShopScene";
    private const string ShootingScene = "ShootingScene";

    public enum SceneIndex
    {
        LogInScene,
        SelectScene,
        GameScene,
        ShopScene,
        ShootingScene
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

            case SceneIndex.ShopScene:
                SceneManager.LoadScene(ShopScene);
                break;
            
            case SceneIndex.ShootingScene:
                SceneManager.LoadScene(ShootingScene);
                break;
            
            default:
                throw new ArgumentOutOfRangeException(nameof(sceneIndex), sceneIndex, null);
        }
    }
}