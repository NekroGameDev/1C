using ShapeSorter;
using UnityEngine;

/// <summary>
/// Сигнал правильного размещения фигуры
/// </summary>
public struct ShapeCorrectlyPlacedSignal
{
    public ShapeType ShapeType;
    public Vector3 Position;
}

/// <summary>
/// Сигнал неправильного размещения фигуры
/// </summary>
public struct ShapeIncorrectlyPlacedSignal
{
    public ShapeType ShapeType;
    public Vector3 Position;
}

/// <summary>
/// Сигнал достижения фигурой конца экрана
/// </summary>
public struct ShapeReachedEndSignal
{
    public ShapeType ShapeType;
    public Vector3 Position;
}

/// <summary>
/// Сигнал окончания игры
/// </summary>
public struct GameEndedSignal
{
    public bool Victory;
    public int FinalScore;
    public int NewHealth;
}

/// <summary>
/// Сигнал изменения счета
/// </summary>
public struct ScoreChangedSignal
{
    public int NewScore;
    public int PreviousScore;
}

/// <summary>
/// Сигнал изменения здоровья
/// </summary>
public struct HealthChangedSignal
{
    public int NewHealth;
    public int PreviousHealth;
}

/// <summary>
/// Сигнал спавна фигуры
/// </summary>
public struct ShapeSpawnedSignal
{
    public ShapeType ShapeType;
    public int LaneIndex;
    public Vector3 Position;
}

/// <summary>
/// Сигнал обработанной фигуры
/// </summary>
public struct ShapeProcessedSignal
{
    public ShapeType ShapeType;
    public bool Correctly;
}
