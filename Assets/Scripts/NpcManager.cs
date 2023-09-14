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
        
        //TODO: Move to a different script and link to Player Prefs
        SetLockedState(GameTypeEnum.Match3, true);
        SetLockedState(GameTypeEnum.BrickBreaker, false);
        SetLockedState(GameTypeEnum.NinJump, false);
        SetLockedState(GameTypeEnum.FightingGame, false);
    }
    
    private static void OnNpcInternalTriggerEnter(GameTypeEnum obj, GameType gameType)
    {
        switch (obj)
        {
            //TODO: Handle NPC Tutorial and Dialogs call here
            case GameTypeEnum.Match3:
                Debug.LogError(gameType.IsUnlocked ? $"Unlocked {obj}" : $"Locked {obj}");
                break;
            case GameTypeEnum.BrickBreaker:
                Debug.LogError(gameType.IsUnlocked ? $"Unlocked {obj}" : $"Locked {obj}");
                break;
            case GameTypeEnum.NinJump:
                Debug.LogError(gameType.IsUnlocked ? $"Unlocked {obj}" : $"Locked {obj}");
                break;
            case GameTypeEnum.FightingGame:
                Debug.LogError(gameType.IsUnlocked ? $"Unlocked {obj}" : $"Locked {obj}");
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(obj), obj, null);
        }
    }
    
    private static void OnPortalInternalTriggerEnter(GameTypeEnum obj, GameType gameType)
    {
        switch (obj)
        {
            //TODO: Handle Scene Switching when ready
            case GameTypeEnum.Match3:
                if (gameType.IsUnlocked)
                {
                    Debug.LogError($"{obj} Game Loading");
                    AppController.AppControllerInstance.sceneSwitcherInstance.SwitchToScene(SceneType.Match3Game);
                    break;
                }
                else
                {
                    //Add Locked State logic/sequence here
                    break;
                }
            case GameTypeEnum.BrickBreaker:
                if (gameType.IsUnlocked)
                {
                    Debug.LogError($"{obj} Game Loading");
                    //AppController.AppControllerInstance.sceneSwitcherInstance.SwitchToScene(SceneType.BrickBreakerGame);
                    break;
                }
                else
                {
                    //Add Locked State logic/sequence here
                    break;
                }
            case GameTypeEnum.NinJump:
                if (gameType.IsUnlocked)
                {
                    Debug.LogError($"{obj} Game Loading");
                    //AppController.AppControllerInstance.sceneSwitcherInstance.SwitchToScene(SceneType.NinJump);
                    break;
                }
                else
                {
                    //Add Locked State logic/sequence here
                    break;
                }
            case GameTypeEnum.FightingGame:
                if (gameType.IsUnlocked)
                {
                    Debug.LogError($"{obj} Game Loading");
                    //AppController.AppControllerInstance.sceneSwitcherInstance.SwitchToScene(SceneType.FightingGame);
                    break;
                }
                else
                {
                    //Add Locked State logic/sequence here
                    break;
                }
            default:
                throw new ArgumentOutOfRangeException(nameof(obj), obj, null);
        }
    }

    private void SetLockedState(GameTypeEnum gameTypeEnum, bool state)
    {
        var npcGameType = npcTypes.Find(a => a.GameTypeEnum == gameTypeEnum);
        if (npcGameType)
        {
            npcGameType.IsUnlocked = state;
        }
        
        var portalGameType = gamePortalTypes.Find(a => a.GameTypeEnum == gameTypeEnum);
        if (portalGameType)
        {
            portalGameType.IsUnlocked = state;
        }
    }
}
