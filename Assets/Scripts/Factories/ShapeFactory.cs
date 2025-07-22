using UnityEngine;
using System.Collections.Generic;
using Zenject;

namespace ShapeSorter
{
    [System.Serializable]
    public class ShapePrefabData
    {
        public ShapeType shapeType;
        public GameObject prefab;
    }
    
    public class ShapeFactory : MonoBehaviour
    {
        [Header("Shape Prefabs")]
        [SerializeField] private ShapePrefabData[] shapePrefabs;
        
        private Dictionary<ShapeType, GameObject> shapePrefabDict;
        private DiContainer _container;
        
        public class Factory : PlaceholderFactory<ShapeType, Vector3, Transform, GameObject>
        {
        }
        
        [Inject]
        public void Construct(DiContainer container)
        {
            _container = container;
        }
        
        private void Awake()
        {
            InitializePrefabDictionary();
        }
        
        private void InitializePrefabDictionary()
        {
            shapePrefabDict = new Dictionary<ShapeType, GameObject>();
            
            foreach (var data in shapePrefabs)
            {
                if (!shapePrefabDict.ContainsKey(data.shapeType))
                {
                    shapePrefabDict.Add(data.shapeType, data.prefab);
                }
                else
                {
                    Debug.LogWarning($"Duplicate shape type found: {data.shapeType}");
                }
            }
        }
        
        public GameObject CreateShape(ShapeType shapeType, Vector3 position, Transform parent = null)
        {
            if (!shapePrefabDict.ContainsKey(shapeType))
            {
                Debug.LogError($"No prefab found for shape type: {shapeType}");
                return null;
            }
            
            GameObject shapePrefab = shapePrefabDict[shapeType];
            GameObject createdShape = _container.InstantiatePrefab(shapePrefab, position, Quaternion.identity, parent);
            
            Shape shapeComponent = createdShape.GetComponent<Shape>();
            if (shapeComponent != null)
            {
                shapeComponent.Initialize(shapeType);
                
                shapeComponent.PlaySpawnEffect();
                
                Debug.Log($"ShapeFactory: создана фигура {shapeType} с инъекцией зависимостей и эффектом спавна");
            }
            else
            {
                Debug.LogError($"Shape component not found on prefab: {shapeType}");
            }
            
            return createdShape;
        }
        
        
        public GameObject CreateRandomShape(Vector3 position, Transform parent = null)
        {
            ShapeType[] allTypes = System.Enum.GetValues(typeof(ShapeType)) as ShapeType[];
            ShapeType randomType = allTypes[Random.Range(0, allTypes.Length)];
            
            return CreateShape(randomType, position, parent);
        }
        
        public bool IsShapeAvailable(ShapeType shapeType)
        {
            return shapePrefabDict.ContainsKey(shapeType);
        }
        
        public ShapeType[] GetAvailableShapeTypes()
        {
            ShapeType[] types = new ShapeType[shapePrefabDict.Count];
            shapePrefabDict.Keys.CopyTo(types, 0);
            return types;
        }
    }
}
