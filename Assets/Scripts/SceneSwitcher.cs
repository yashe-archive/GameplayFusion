using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum SceneType
{
    MainMenu,
    BaseGame,
    Match3Game,
    BrickBreakerGame,
    NinJumpGame,
    FightingGame
}

public class SceneSwitcher : MonoBehaviour
{
    public SceneType CurrentSceneType { get; private set; }

    private Action _callback;
    
    private void Awake()
    {
        _callback = null;
        CurrentSceneType = SceneType.MainMenu;
        
        SceneManager.sceneLoaded -= SceneManagerOnSceneLoaded;
        SceneManager.sceneLoaded += SceneManagerOnSceneLoaded;
    }

    private void SceneManagerOnSceneLoaded(Scene arg0, LoadSceneMode arg1)
    {
        if (Enum.TryParse(arg0.name, true, out SceneType sceneType))
        {
            CurrentSceneType = sceneType;
        }

        Time.timeScale = 1;
        _callback?.Invoke();
    }

    public void SwitchToScene(SceneType sceneType, Action callback = null)
    {
        //Add switch case for each SceneType if needed
        _callback = callback;
        SceneManager.LoadScene(sceneType.ToString(), LoadSceneMode.Single);
    }
}
