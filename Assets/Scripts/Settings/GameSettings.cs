using System;
using UnityEngine;

namespace ShapeSorter
{
    /// <summary>
    /// Диапазон значений для настроек
    /// </summary>
    [Serializable]
    public struct FloatRange
    {
        public float min;
        public float max;
        
        public FloatRange(float min, float max)
        {
            this.min = min;
            this.max = max;
        }
    }
    
    /// <summary>
    /// Диапазон целых чисел для настроек
    /// </summary>
    [Serializable]
    public struct IntRange
    {
        public int min;
        public int max;
        
        public IntRange(int min, int max)
        {
            this.min = min;
            this.max = max;
        }
    }
    
    /// <summary>
    /// Настройки игры
    /// </summary>
    [CreateAssetMenu(fileName = "GameSettings", menuName = "Shape Sorter/Game Settings")]
    public class GameSettings : ScriptableObject
    {
        [Header("Spawn Settings")]
        [Tooltip("Количество фигур для победы")]
        public IntRange shapesToSpawn = new IntRange(10, 20);
        
        [Tooltip("Таймаут появления фигур (секунды)")]
        public FloatRange spawnTimeout = new FloatRange(0.5f, 2.0f);
        
        [Header("Movement Settings")]
        [Tooltip("Скорость движения фигур")]
        public FloatRange shapeSpeed = new FloatRange(1.0f, 3.0f);
        
        [Header("Player Settings")]
        [Tooltip("Количество жизней игрока")]
        public int playerHealth = 3;
        
        [Header("Lane Settings")]
        [Tooltip("Позиции линий по Y")]
        public float[] laneYPositions = { 2f, 0f, -2f };
        
        [Header("Screen Bounds")]
        [Tooltip("Левая граница спавна")]
        public float leftSpawnX = -10f;
        
        [Tooltip("Правая граница (конец пути)")]
        public float rightEndX = 10f;
    }
}
