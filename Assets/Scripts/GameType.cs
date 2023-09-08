using System;
using JetBrains.Annotations;
using UnityEngine;

public enum GameTypeEnum
{
    Match3,
    BrickBreaker,
    NinJump,
    FightingGame,
}

public class GameType : MonoBehaviour
{
    public Action<GameTypeEnum,GameType> OnInternalTriggerEnter;

    [field: SerializeField]
    public GameTypeEnum GameTypeEnum
    {
        get;
        [UsedImplicitly] private set;
    }

    //TODO: Remove SerializedField when done with testing
    [field: SerializeField]
    public bool IsUnlocked
    {
        get;
        set;
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(!other.CompareTag("Player")) return;
        OnInternalTriggerEnter?.Invoke(GameTypeEnum, this);
    }
}
