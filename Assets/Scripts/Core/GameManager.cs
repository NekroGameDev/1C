using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Zenject;
using System.Collections;

namespace ShapeSorter
{
    public class GameManager : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI healthText;
        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private GameObject defeatPanel;
        [SerializeField] private TextMeshProUGUI finalScoreText;
        [SerializeField] private Button victoryRestartButton;
        [SerializeField] private Button defeatRestartButton;

        [Header("Game Components")]
        [SerializeField] private ShapeSpawner shapeSpawner;
        [SerializeField] private SorterSlot[] sorterSlots;

        [Inject] private IGameStateManager _gameStateManager;
        [Inject] private IScoreService _scoreService;
        [Inject] private IHealthService _healthService;
        [Inject] private ISpawnService _spawnService;
        [Inject] private IUIService _uiService;
        [Inject] private SignalBus _signalBus;
        [Inject] private GameSettings _gameSettings;

        public static GameManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            if (_signalBus == null)
            {
                Debug.LogError("SignalBus не инжектирован! Проверьте настройку Zenject.");
                return;
            }

            if (_gameStateManager == null || _scoreService == null || _healthService == null || _spawnService == null)
            {
                Debug.LogError("Один или несколько сервисов не инжектированы! Проверьте настройку Zenject.");
                return;
            }

            _uiService.InitializeUI(scoreText, healthText, victoryPanel, defeatPanel, finalScoreText, victoryRestartButton, defeatRestartButton);

            _signalBus.Subscribe<ShapeCorrectlyPlacedSignal>(OnShapeCorrectlyPlaced);
            _signalBus.Subscribe<ShapeIncorrectlyPlacedSignal>(OnShapeIncorrectlyPlaced);
            _signalBus.Subscribe<ShapeReachedEndSignal>(OnShapeReachedEnd);
            _signalBus.Subscribe<GameEndedSignal>(OnGameEnded);
            _signalBus.Subscribe<ScoreChangedSignal>(OnScoreChanged);
            _signalBus.Subscribe<HealthChangedSignal>(OnHealthChanged);

            if (victoryRestartButton != null)
                victoryRestartButton.onClick.AddListener(RestartGame);
            if (defeatRestartButton != null)
                defeatRestartButton.onClick.AddListener(RestartGame);

            _scoreService.OnScoreChanged += UpdateScoreUI;
            _healthService.OnHealthChanged += UpdateHealthUI;

            StartNewGame();
        }

        private void OnDestroy()
        {
            _signalBus?.Unsubscribe<ShapeCorrectlyPlacedSignal>(OnShapeCorrectlyPlaced);
            _signalBus?.Unsubscribe<ShapeIncorrectlyPlacedSignal>(OnShapeIncorrectlyPlaced);
            _signalBus?.Unsubscribe<ShapeReachedEndSignal>(OnShapeReachedEnd);
            _signalBus?.Unsubscribe<GameEndedSignal>(OnGameEnded);
            _signalBus?.Unsubscribe<ScoreChangedSignal>(OnScoreChanged);
            _signalBus?.Unsubscribe<HealthChangedSignal>(OnHealthChanged);

            if (_scoreService != null)
                _scoreService.OnScoreChanged -= UpdateScoreUI;
            if (_healthService != null)
                _healthService.OnHealthChanged -= UpdateHealthUI;
        }

        private void StartNewGame()
        {
            _spawnService.ClearAllShapes();
            _scoreService.ResetScore();
            _healthService.ResetHealth();
            _gameStateManager.StartNewGame();
            _uiService.HideGameEndPanels();
            _spawnService.ClearAllShapes();
            StartCoroutine(SpawnShapesCoroutine());
        }

        private IEnumerator SpawnShapesCoroutine()
        {
            Debug.Log($"GameManager: Начинаем спавн {_gameStateManager.TotalShapesToSpawn} фигур");

            while (_gameStateManager.ShapesSpawned < _gameStateManager.TotalShapesToSpawn && _gameStateManager.IsGameActive)
            {
                float spawnDelay = _gameSettings != null ?
                    Random.Range(_gameSettings.spawnTimeout.min, _gameSettings.spawnTimeout.max) :
                    Random.Range(0.5f, 2.0f);

                yield return new WaitForSeconds(spawnDelay);

                if (_gameStateManager.IsGameActive)
                {
                    _spawnService.SpawnRandomShape();
                    _gameStateManager.IncrementShapesSpawned();
                }
            }
        }

        private void OnShapeCorrectlyPlaced(ShapeCorrectlyPlacedSignal signal)
        {
            _scoreService.AddScore(1);
            _gameStateManager.IncrementShapesProcessed();
            _gameStateManager.CheckWinCondition();
        }

        private void OnShapeIncorrectlyPlaced(ShapeIncorrectlyPlacedSignal signal)
        {
            _healthService.TakeDamage();
            _gameStateManager.IncrementShapesProcessed();

            if (!_healthService.IsAlive)
            {
                _gameStateManager.EndGame(false);
            }
            else
            {
                _gameStateManager.CheckWinCondition();
            }
        }

        private void OnShapeReachedEnd(ShapeReachedEndSignal signal)
        {
            _healthService.TakeDamage();
            _gameStateManager.IncrementShapesProcessed();

            if (!_healthService.IsAlive)
            {
                _gameStateManager.EndGame(false);
            }
            else
            {
                _gameStateManager.CheckWinCondition();
            }
        }

        private void OnGameEnded(GameEndedSignal signal)
        {
            StopAllCoroutines();
            StopAllShapes();

            if (signal.Victory)
            {
                _uiService.ShowVictoryPanel(_scoreService.CurrentScore);
            }
            else
            {
                _uiService.ShowDefeatPanel();
            }
        }

        private void OnScoreChanged(ScoreChangedSignal signal)
        {
            _uiService.UpdateScore(signal.NewScore);
        }

        private void OnHealthChanged(HealthChangedSignal signal)
        {
            _uiService.UpdateHealth(signal.NewHealth);
        }

        private void UpdateScoreUI(int score)
        {
            _uiService.UpdateScore(score);
        }

        private void UpdateHealthUI(int health)
        {
            _uiService.UpdateHealth(health);
        }

        private void StopAllShapes()
        {
            Shape[] activeShapes = FindObjectsOfType<Shape>();
            foreach (Shape shape in activeShapes)
            {
                if (shape != null)
                {
                    shape.StopMovement();
                    Destroy(shape.gameObject);
                }
            }
            _spawnService.ClearAllShapes();
        }

        public bool IsGameEnded()
        {
            return !_gameStateManager.IsGameActive;
        }

        private void RestartGame()
        {
            StartNewGame();
        }
    }
}
