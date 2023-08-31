using System;
using System.Collections.Generic;
using UnityEngine;

public class NpcManager : MonoBehaviour
{
    [SerializeField]private List<GameType> npcTypes;
    [SerializeField]private List<GameType> gamePortalTypes;

    private void Start()
    {
        foreach (var npcType in npcTypes)
        {
            npcType.OnInternalTriggerEnter -= OnNpcInternalTriggerEnter;
            npcType.OnInternalTriggerEnter += OnNpcInternalTriggerEnter;
        }

        foreach (var portalType in gamePortalTypes)
        {
            portalType.OnInternalTriggerEnter -= OnPortalInternalTriggerEnter;
            portalType.OnInternalTriggerEnter += OnPortalInternalTriggerEnter;
        }
    }

    private void OnPortalInternalTriggerEnter(GameTypeEnum obj)
    {
        Debug.LogError($"{obj} Game Loading");
        switch (obj)
        {
            //TODO: Handle Scene Switching when ready
            case GameTypeEnum.Match3:
                //AppController.AppControllerInstance.sceneSwitcherInstance.SwitchToScene(SceneType.Match3Game);
                break;
            case GameTypeEnum.BrickBreaker:
                //AppController.AppControllerInstance.sceneSwitcherInstance.SwitchToScene(SceneType.BrickBreakerGame);
                break;
            case GameTypeEnum.NinJump:
                //AppController.AppControllerInstance.sceneSwitcherInstance.SwitchToScene(SceneType.NinJump);
                break;
            case GameTypeEnum.FightingGame:
                //AppController.AppControllerInstance.sceneSwitcherInstance.SwitchToScene(SceneType.FightingGame);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(obj), obj, null);
        }
    }

    private static void OnNpcInternalTriggerEnter(GameTypeEnum obj)
    {
        Debug.LogError($"{obj} NPC tutorial");
        switch (obj)
        {
            //TODO: Handle NPC Tutorial and Dialogs call here
            case GameTypeEnum.Match3:
                break;
            case GameTypeEnum.BrickBreaker:
                break;
            case GameTypeEnum.NinJump:
                break;
            case GameTypeEnum.FightingGame:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(obj), obj, null);
        }
    }
}
