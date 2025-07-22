using UnityEngine;
using Zenject;
using System.Collections;
using ShapeSorter;

public class GameStateManager : IGameStateManager
{
    GameSettings _gameSettings;
    SignalBus _signalBus;

    public GameState CurrentState { get; private set; }
    public bool IsGameActive => CurrentState == GameState.Playing;
    public int TotalShapesToSpawn { get; private set; }
    public int ShapesSpawned { get; private set; }
    public int ShapesProcessed { get; private set; }

    public GameStateManager(GameSettings gameSettings, SignalBus signalBus)
    {
        _gameSettings = gameSettings;
        _signalBus = signalBus;
        CurrentState = GameState.Menu;
    }

    public void StartNewGame()
    {
        CurrentState = GameState.Playing;
        TotalShapesToSpawn = Random.Range(_gameSettings.shapesToSpawn.min, _gameSettings.shapesToSpawn.max);
        ShapesSpawned = 0;
        ShapesProcessed = 0;
        Debug.Log($"GameStateManager: Новая игра начата. Фигур для спавна: {TotalShapesToSpawn}");
    }

    public void EndGame(bool victory)
    {
        CurrentState = victory ? GameState.Victory : GameState.Defeat;
        _signalBus.Fire(new GameEndedSignal
        {
            Victory = victory,
            FinalScore = 0,
            NewHealth = 0
        });
    }

    public void IncrementShapesSpawned()
    {
        ShapesSpawned++;
    }

    public void IncrementShapesProcessed()
    {
        ShapesProcessed++;
    }

    public void CheckWinCondition()
    {
        if (ShapesProcessed >= TotalShapesToSpawn && CurrentState == GameState.Playing)
        {
            EndGame(true);
        }
    }
}

public class ScoreService : IScoreService
{
    public int CurrentScore { get; private set; }
    public event System.Action<int> OnScoreChanged;

    SignalBus _signalBus;

    public ScoreService(SignalBus signalBus)
    {
        _signalBus = signalBus;
    }

    public void AddScore(int points)
    {
        int previousScore = CurrentScore;
        CurrentScore += points;
        OnScoreChanged?.Invoke(CurrentScore);
        _signalBus?.Fire(new ScoreChangedSignal
        {
            NewScore = CurrentScore,
            PreviousScore = previousScore
        });
    }

    public void ResetScore()
    {
        int previousScore = CurrentScore;
        CurrentScore = 0;
        OnScoreChanged?.Invoke(CurrentScore);
        _signalBus?.Fire(new ScoreChangedSignal
        {
            NewScore = CurrentScore,
            PreviousScore = previousScore
        });
    }
}

public class HealthService : IHealthService
{
    GameSettings _gameSettings;
    SignalBus _signalBus;
    public int CurrentHealth { get; private set; }
    public int MaxHealth => _gameSettings.playerHealth;
    public bool IsAlive => CurrentHealth > 0;
    public event System.Action<int> OnHealthChanged;

    public HealthService(GameSettings gameSettings, SignalBus signalBus)
    {
        _gameSettings = gameSettings;
        _signalBus = signalBus;
        ResetHealth();
    }

    public void TakeDamage()
    {
        if (IsAlive)
        {
            int previousHealth = CurrentHealth;
            CurrentHealth--;
            OnHealthChanged?.Invoke(CurrentHealth);
            _signalBus?.Fire(new HealthChangedSignal
            {
                NewHealth = CurrentHealth,
                PreviousHealth = previousHealth
            });
        }
    }

    public void ResetHealth()
    {
        int previousHealth = CurrentHealth;
        CurrentHealth = MaxHealth;
        OnHealthChanged?.Invoke(CurrentHealth);
        _signalBus?.Fire(new HealthChangedSignal
        {
            NewHealth = CurrentHealth,
            PreviousHealth = previousHealth
        });
    }
}

public class UIService : IUIService
{
    IGameStateManager _gameStateManager;
    SignalBus _signalBus;

    private TMPro.TextMeshProUGUI scoreText;
    private TMPro.TextMeshProUGUI healthText;
    private UnityEngine.GameObject victoryPanel;
    private UnityEngine.GameObject defeatPanel;
    private TMPro.TextMeshProUGUI finalScoreText;
    private UnityEngine.UI.Button victoryRestartButton;
    private UnityEngine.UI.Button defeatRestartButton;

    public void InitializeUI(
        TMPro.TextMeshProUGUI scoreText,
        TMPro.TextMeshProUGUI healthText,
        UnityEngine.GameObject victoryPanel,
        UnityEngine.GameObject defeatPanel,
        TMPro.TextMeshProUGUI finalScoreText,
        UnityEngine.UI.Button victoryRestartButton,
        UnityEngine.UI.Button defeatRestartButton)
    {
        this.scoreText = scoreText;
        this.healthText = healthText;
        this.victoryPanel = victoryPanel;
        this.defeatPanel = defeatPanel;
        this.finalScoreText = finalScoreText;
        this.victoryRestartButton = victoryRestartButton;
        this.defeatRestartButton = defeatRestartButton;
    }

    public UIService(IGameStateManager gameStateManager, SignalBus signalBus)
    {
        _gameStateManager = gameStateManager;
        _signalBus = signalBus;
        signalBus.Subscribe<ScoreChangedSignal>(OnScoreChanged);
        signalBus.Subscribe<HealthChangedSignal>(OnHealthChanged);
        signalBus.Subscribe<GameEndedSignal>(OnGameEnded);
    }

    void OnScoreChanged(ScoreChangedSignal signal)
    {
        UpdateScore(signal.NewScore);
    }

    void OnHealthChanged(HealthChangedSignal signal)
    {
        UpdateHealth(signal.NewHealth);
    }

    void OnGameEnded(GameEndedSignal signal)
    {
        if (signal.Victory)
            ShowVictoryPanel(signal.FinalScore);
        else
            ShowDefeatPanel();
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = $"{score}";
    }

    public void UpdateHealth(int health)
    {
        if (healthText != null)
            healthText.text = $"{health}";
    }

    public void ShowVictoryPanel(int finalScore)
    {
        if (finalScoreText != null)
            finalScoreText.text = $"Score: {finalScore}";
        if (victoryPanel != null)
            victoryPanel.SetActive(true);
    }

    public void ShowDefeatPanel()
    {
        if (defeatPanel != null)
            defeatPanel.SetActive(true);
    }

    public void HideGameEndPanels()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
        if (defeatPanel != null)
            defeatPanel.SetActive(false);
    }
}

public class SpawnService : ISpawnService
{
    GameSettings _gameSettings;
    SignalBus _signalBus;
    Transform _shapesParent;
    ShapeSorter.ShapeSpawner _shapeSpawner;

    public SpawnService(GameSettings gameSettings, SignalBus signalBus, ShapeSorter.ShapeSpawner shapeSpawner)
    {
        _gameSettings = gameSettings;
        _signalBus = signalBus;
        _shapeSpawner = shapeSpawner;
        _shapesParent = new GameObject("Active Shapes").transform;

        if (_shapeSpawner == null)
        {
            Debug.LogError("ShapeSpawner не инжектирован! Добавьте ShapeSpawner в сцену и проверьте конфигурацию Zenject.");
        }
        else
        {
            Debug.Log("SpawnService: ShapeSpawner успешно инжектирован");
        }
    }

    public void SpawnRandomShape()
    {
        if (_shapeSpawner != null)
        {
            var spawnedShape = _shapeSpawner.SpawnRandomShape();
            if (spawnedShape != null)
            {
                var shape = spawnedShape.GetComponent<ShapeSorter.Shape>();
                if (shape != null)
                {
                    _signalBus.Fire(new ShapeSpawnedSignal
                    {
                        ShapeType = shape.ShapeType,
                        LaneIndex = shape.LaneIndex,
                        Position = spawnedShape.transform.position
                    });
                }
            }
        }
        else
        {
            CreateTestCube();
        }
    }

    private void CreateTestCube()
    {
        var testCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        testCube.name = "TestShape";
        testCube.transform.position = new Vector3(-8, 0, 0);
        testCube.transform.parent = _shapesParent;
        var rigidbody = testCube.AddComponent<Rigidbody>();
        rigidbody.linearVelocity = Vector3.right * 2f;
        rigidbody.useGravity = false;
        GameObject.Destroy(testCube, 10f);
    }

    public void ClearAllShapes()
    {
        if (_shapesParent != null)
        {
            for (int i = _shapesParent.childCount - 1; i >= 0; i--)
            {
                GameObject.DestroyImmediate(_shapesParent.GetChild(i).gameObject);
            }
        }
        Shape[] allShapes = Object.FindObjectsOfType<Shape>();
        foreach (Shape shape in allShapes)
        {
            if (shape != null)
            {
                GameObject.DestroyImmediate(shape.gameObject);
            }
        }
    }

    public int GetActiveShapeCount()
    {
        return _shapesParent != null ? _shapesParent.childCount : 0;
    }
}
