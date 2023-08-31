using System;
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
    public Action<GameTypeEnum> OnInternalTriggerEnter;
    [SerializeField]private GameTypeEnum gameType;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(!other.CompareTag("Player")) return;
        OnInternalTriggerEnter?.Invoke(gameType);
    }
}
