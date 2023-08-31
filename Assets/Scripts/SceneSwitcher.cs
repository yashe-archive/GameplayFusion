using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum SceneType
{
    MainMenu,
    BaseGame,
    Match3Game,
    BrickBreakerGame,
    VerticalScroller,
    FightingGame
}


public class SceneSwitcher : MonoBehaviour
{
    private Action _callback;
    
    private void Awake()
    {
        _callback = null;
        
        SceneManager.sceneLoaded -= SceneManagerOnSceneLoaded;
        SceneManager.sceneLoaded += SceneManagerOnSceneLoaded;
    }

    private void SceneManagerOnSceneLoaded(Scene arg0, LoadSceneMode arg1)
    {
        _callback?.Invoke();
    }

    public void SwitchToScene(SceneType sceneType,Action callback)
    {
        //Add switch case for each SceneType if needed
        _callback = callback;
        SceneManager.LoadScene(sceneType.ToString(), LoadSceneMode.Additive);
    }
}
