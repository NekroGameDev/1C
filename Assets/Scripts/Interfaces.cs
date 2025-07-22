
using System;
using UnityEngine;
using ShapeSorter;

public interface IGameStateManager
{
    GameState CurrentState { get; }
    bool IsGameActive { get; }
    int TotalShapesToSpawn { get; }
    int ShapesSpawned { get; }
    int ShapesProcessed { get; }
    
    void StartNewGame();
    void EndGame(bool victory);
    void IncrementShapesSpawned();
    void IncrementShapesProcessed();
    void CheckWinCondition();
}

/// <summary>
/// Сервис управления счетом
/// </summary>
public interface IScoreService
{
    int CurrentScore { get; }
    void AddScore(int points);
    void ResetScore();
    event Action<int> OnScoreChanged;
}

/// <summary>
/// Сервис управления здоровьем игрока
/// </summary>
public interface IHealthService
{
    int CurrentHealth { get; }
    int MaxHealth { get; }
    void TakeDamage();
    void ResetHealth();
    bool IsAlive { get; }
    event Action<int> OnHealthChanged;
}

/// <summary>
/// Сервис спавна фигур
/// </summary>
public interface ISpawnService
{
    void SpawnRandomShape();
    void ClearAllShapes();
    int GetActiveShapeCount();
}

/// <summary>
/// Сервис управления UI
/// </summary>
public interface IUIService
{
    void UpdateScore(int score);
    void UpdateHealth(int health);
    void ShowVictoryPanel(int finalScore);
    void ShowDefeatPanel();
    void HideGameEndPanels();
    void InitializeUI(
        TMPro.TextMeshProUGUI scoreText,
        TMPro.TextMeshProUGUI healthText,
        UnityEngine.GameObject victoryPanel,
        UnityEngine.GameObject defeatPanel,
        TMPro.TextMeshProUGUI finalScoreText,
        UnityEngine.UI.Button victoryRestartButton,
        UnityEngine.UI.Button defeatRestartButton
    );
}

/// <summary>
/// Состояния игры
/// </summary>
public enum GameState
{
    Menu,
    Playing,
    Victory,
    Defeat
}
