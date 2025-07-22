using UnityEngine;
using System.Collections;
using Zenject;

namespace ShapeSorter
{
    public class ShapeSpawner : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private ShapeFactory shapeFactory;
        [SerializeField] private GameSettings gameSettings;
        
        [Header("Spawn Points")]
        [SerializeField] private Transform[] laneSpawnPoints;
        
        private Transform shapesParent;
        private SignalBus _signalBus;
        
        [Inject]
        public void Construct(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }
        
        private void Start()
        {
            shapesParent = new GameObject("Active Shapes").transform;
            
            if (laneSpawnPoints == null || laneSpawnPoints.Length == 0)
            {
                CreateLaneSpawnPoints();
            }
        }
        
        private void CreateLaneSpawnPoints()
        {
            laneSpawnPoints = new Transform[gameSettings.laneYPositions.Length];
            
            for (int i = 0; i < gameSettings.laneYPositions.Length; i++)
            {
                GameObject spawnPoint = new GameObject($"Lane {i} Spawn Point");
                spawnPoint.transform.parent = transform;
                spawnPoint.transform.position = new Vector3(gameSettings.leftSpawnX, gameSettings.laneYPositions[i], 0);
                
                laneSpawnPoints[i] = spawnPoint.transform;
            }
        }
        
        public GameObject SpawnRandomShape()
        {
            int randomLane = Random.Range(0, laneSpawnPoints.Length);
            Transform spawnPoint = laneSpawnPoints[randomLane];
            
            GameObject spawnedShape = shapeFactory.CreateRandomShape(spawnPoint.position, shapesParent);
            
            if (spawnedShape != null)
            {
                Shape shapeComponent = spawnedShape.GetComponent<Shape>();
                if (shapeComponent != null)
                {
                    float speed = Random.Range(gameSettings.shapeSpeed.min, gameSettings.shapeSpeed.max);
                    shapeComponent.SetMovementSpeed(speed);
                    shapeComponent.SetLaneIndex(randomLane);
                }
                
                if (_signalBus != null)
                {
                    var shape = spawnedShape.GetComponent<Shape>();
                    if (shape != null)
                    {
                        _signalBus.Fire(new ShapeSpawnedSignal
                        {
                            ShapeType = shape.ShapeType,
                            LaneIndex = randomLane,
                            Position = spawnPoint.position
                        });
                    }
                }
            }
            
            return spawnedShape;
        }
        
        public GameObject SpawnShape(ShapeType shapeType, int laneIndex)
        {
            if (laneIndex < 0 || laneIndex >= laneSpawnPoints.Length)
            {
                Debug.LogError($"Invalid lane index: {laneIndex}");
                return null;
            }
            
            Transform spawnPoint = laneSpawnPoints[laneIndex];
            GameObject spawnedShape = shapeFactory.CreateShape(shapeType, spawnPoint.position, shapesParent);
            
            if (spawnedShape != null)
            {
                Shape shapeComponent = spawnedShape.GetComponent<Shape>();
                if (shapeComponent != null)
                {
                    float speed = Random.Range(gameSettings.shapeSpeed.min, gameSettings.shapeSpeed.max);
                    shapeComponent.SetMovementSpeed(speed);
                    shapeComponent.SetLaneIndex(laneIndex);
                }
                
                if (_signalBus != null)
                {
                    _signalBus.Fire(new ShapeSpawnedSignal
                    {
                        ShapeType = shapeType,
                        LaneIndex = laneIndex,
                        Position = spawnPoint.position
                    });
                }
            }
            
            return spawnedShape;
        }
        
        public void ClearAllShapes()
        {
            if (shapesParent != null)
            {
                for (int i = shapesParent.childCount - 1; i >= 0; i--)
                {
                    DestroyImmediate(shapesParent.GetChild(i).gameObject);
                }
            }
        }
        
        public int GetActiveShapeCount()
        {
            return shapesParent != null ? shapesParent.childCount : 0;
        }
    }
}
