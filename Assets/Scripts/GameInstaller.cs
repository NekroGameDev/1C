using Zenject;
using ShapeSorter;
using UnityEngine;

public class GameInstaller : MonoInstaller
{
    [Header("Game Settings")]
    [SerializeField] private GameSettings gameSettings;

    public override void InstallBindings()
    {
        // Биндинг настроек игры  
        Container.Bind<GameSettings>().FromInstance(gameSettings).AsSingle();

        // Основные сервисы игры  
        Container.Bind<IGameStateManager>().To<GameStateManager>().AsSingle();
        Container.Bind<IScoreService>().To<ScoreService>().AsSingle();
        Container.Bind<IHealthService>().To<HealthService>().AsSingle();
        Container.Bind<ISpawnService>().To<SpawnService>().AsSingle();
        Container.Bind<IUIService>().To<UIService>().AsSingle();

        // Компоненты из сцены
        Container.Bind<ShapeFactory>().FromComponentInHierarchy().AsSingle();
        Container.Bind<ShapeSpawner>().FromComponentInHierarchy().AsSingle();
        
        // Фабрики
        Container.BindFactory<ShapeType, Vector3, Transform, GameObject, ShapeFactory.Factory>();

        // Сигналы (события Zenject)  
        SignalBusInstaller.Install(Container);

        // Декларируем сигналы  
        Container.DeclareSignal<ShapeCorrectlyPlacedSignal>();
        Container.DeclareSignal<ShapeIncorrectlyPlacedSignal>();
        Container.DeclareSignal<ShapeReachedEndSignal>();
        Container.DeclareSignal<GameEndedSignal>();
        Container.DeclareSignal<ScoreChangedSignal>();
        Container.DeclareSignal<HealthChangedSignal>();

        // Биндинг сервисов напрямую без адаптеров

        // Декларируем дополнительные сигналы  
        Container.DeclareSignal<ShapeSpawnedSignal>();
        Container.DeclareSignal<ShapeProcessedSignal>();
    }
}
