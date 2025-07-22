using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using Zenject;

namespace ShapeSorter
{
    [RequireComponent(typeof(Collider2D))]
    public class Shape : MonoBehaviour
    {
        [Header("Shape Settings")]
        [SerializeField] private ShapeType shapeType;
        
        [Header("Visual Components")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        
        [Header("Effects")]
        [SerializeField] public GameObject explosionEffectPrefab;
        [SerializeField] public GameObject correctPlacementEffectPrefab;
        [SerializeField] public GameObject incorrectPlacementEffectPrefab;
        [SerializeField] public GameObject pickupEffectPrefab;
        [SerializeField] public GameObject spawnEffectPrefab;
        
        
        
        private Vector3 originalPosition;
        private Vector3 dragOffset;
        private Camera mainCamera;
        private int laneIndex;
        private bool hasReachedEnd = false;
        private float movementSpeed = 2f;
        private bool isBeingDragged = false;

        private SignalBus _signalBus;
        private GameSettings _gameSettings;
        
        public ShapeType ShapeType => shapeType;
        public bool IsBeingDragged => isBeingDragged;
        public int LaneIndex => laneIndex;
        
        [Inject]
        public void Construct(SignalBus signalBus, GameSettings gameSettings)
        {
            _signalBus = signalBus;
            _gameSettings = gameSettings;
            Debug.Log($"Shape.Construct: SignalBus={_signalBus != null}, GameSettings={_gameSettings != null}");
        }
        
        private void Awake()
        {
            mainCamera = Camera.main;
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();
        }
        
        private void Start()
        {
            originalPosition = transform.position;
            
            if (_signalBus == null)
            {
                Debug.LogError($"Shape {name}: SignalBus не инжектирован! Фигуры не смогут отправлять события.");
            }
            
            if (_gameSettings == null)
            {
                Debug.LogError($"Shape {name}: GameSettings не инжектированы! Используются значения по умолчанию.");
            }
        }

        public void StopMovement()
        {
            movementSpeed = 0f;
        }
        
        private void Update()
        {
            if (!isBeingDragged && !hasReachedEnd && !GameManager.Instance.IsGameEnded())
            {
                MoveRight();
                CheckBounds();
            }
            
            HandleDragWithInputSystem();
        }
        
        private void HandleDragWithInputSystem()
        {
            if (isBeingDragged)
            {
                if (Mouse.current.leftButton.wasReleasedThisFrame)
                {
                    OnMouseUpManual();
                }
                else
                {
                    OnMouseDragManual();
                }
            }
        }
        
        private void OnMouseDragManual()
        {
            if (isBeingDragged)
            {
                Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
                Vector3 mousePos = mainCamera.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, 0));
                mousePos.z = 0;
                transform.position = mousePos + dragOffset;
            }
        }
        
        private void OnMouseUpManual()
        {
            if (isBeingDragged)
            {
                isBeingDragged = false;
                
                SorterSlot targetSlot = FindNearestSlot();
                
                if (targetSlot != null && targetSlot.IsShapeInSlot(transform.position))
                {
                    HandleSlotPlacement(targetSlot);
                }
                else
                {
                    ReturnToOriginalPosition();
                }
                
            }
        }

        private void PlayExplosionEffect()
        {
            if (explosionEffectPrefab != null)
            {
                Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
            }
        }

        private void PlayPlacementEffect(bool correct)
        {
            GameObject effectPrefab = correct ? correctPlacementEffectPrefab : incorrectPlacementEffectPrefab;
            
            if (effectPrefab != null)
            {
                Instantiate(effectPrefab, transform.position, Quaternion.identity);
            }
        }

        private void PlayPickupEffect()
        {
            if (pickupEffectPrefab != null)
            {
                Instantiate(pickupEffectPrefab, transform.position, Quaternion.identity);
            }
        }

        public void PlaySpawnEffect()
        {
            if (spawnEffectPrefab != null)
            {
                Instantiate(spawnEffectPrefab, transform.position, Quaternion.identity);
            }
        }

        private void OnEnable()
        {
            EnableMouseInteraction(true);
        }

        private void EnableMouseInteraction(bool enable)
        {
            Collider2D collider = GetComponent<Collider2D>();
            if (collider != null)
            {
                collider.enabled = enable;
            }
        }
        
        public void Initialize(ShapeType type)
        {
            shapeType = type;
        }
        
        public void SetMovementSpeed(float speed)
        {
            movementSpeed = speed;
        }
        
        public void SetLaneIndex(int index)
        {
            laneIndex = index;
        }
        
        private void MoveRight()
        {
            transform.Translate(Vector3.right * movementSpeed * Time.deltaTime);
        }
        
        private void CheckBounds()
        {
            float rightBound = _gameSettings?.rightEndX ?? 10f;
            
            if (transform.position.x >= rightBound)
            {
                hasReachedEnd = true;
                ExplodeShape();
                
                if (_signalBus != null)
                {
                    _signalBus.Fire(new ShapeReachedEndSignal
                    {
                        ShapeType = shapeType,
                        Position = transform.position
                    });
                }
                else
                {
                    Debug.LogError($"Shape {name}: не может отправить сигнал - SignalBus отсутствует!");
                }
            }
        }
        
        private void OnMouseDown()
        {
            if (!isBeingDragged)
            {
                isBeingDragged = true;
                originalPosition = transform.position;
                
                Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
                Vector3 mousePos = mainCamera.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, 0));
                mousePos.z = 0;
                dragOffset = transform.position - mousePos;
                
                PlayPickupEffect();
                
            }
        }
        
        private SorterSlot FindNearestSlot()
        {
            SorterSlot[] slots = FindObjectsOfType<SorterSlot>();
            SorterSlot nearestSlot = null;
            float minDistance = float.MaxValue;
            
            foreach (SorterSlot slot in slots)
            {
                float distance = Vector3.Distance(transform.position, slot.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestSlot = slot;
                }
            }
            
            return nearestSlot;
        }
        
        private void HandleSlotPlacement(SorterSlot slot)
        {
            if (slot.AcceptedShapeType == shapeType)
            {
                PlayPlacementEffect(true);
                DisappearInSlot(slot);
                
                if (_signalBus != null)
                {
                    _signalBus.Fire(new ShapeCorrectlyPlacedSignal
                    {
                        ShapeType = shapeType,
                        Position = transform.position
                    });
                }
            }
            else
            {
                PlayPlacementEffect(false);
                ExplodeShape();
                
                if (_signalBus != null)
                {
                    _signalBus.Fire(new ShapeIncorrectlyPlacedSignal
                    {
                        ShapeType = shapeType,
                        Position = transform.position
                    });
                }
            }
        }
        
        private void DisappearInSlot(SorterSlot slot)
        {
            StartCoroutine(DisappearAnimation(slot));
        }
        
        private IEnumerator DisappearAnimation(SorterSlot slot)
        {
            float duration = 0.3f;
            Vector3 startPos = transform.position;
            Vector3 targetPos = slot.transform.position;
            Vector3 startScale = transform.localScale;
            Vector3 targetScale = Vector3.zero;
            
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                float progress = t / duration;
                transform.position = Vector3.Lerp(startPos, targetPos, progress);
                transform.localScale = Vector3.Lerp(startScale, targetScale, progress);
                
                if (spriteRenderer != null)
                {
                    Color color = spriteRenderer.color;
                    color.a = Mathf.Lerp(1f, 0f, progress);
                    spriteRenderer.color = color;
                }
                
                yield return null;
            }
            
            Destroy(gameObject);
        }
        
        private void ExplodeShape()
        {
            PlayExplosionEffect();
            StartCoroutine(ExplodeAnimation());
        }
        
        private IEnumerator ExplodeAnimation()
        {
            float duration = 0.5f;
            Vector3 originalScale = transform.localScale;
            
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                float progress = t / duration;
                
                transform.localScale = originalScale * (1 + progress * 0.5f);
                
                if (spriteRenderer != null)
                {
                    Color color = spriteRenderer.color;
                    color.a = Mathf.Lerp(1f, 0f, progress);
                    spriteRenderer.color = color;
                }
                
                yield return null;
            }
            
            Destroy(gameObject);
        }
        
        private void ReturnToOriginalPosition()
        {
            StartCoroutine(ReturnAnimation());
        }
        
        private IEnumerator ReturnAnimation()
        {
            float duration = 0.2f;
            Vector3 startPos = transform.position;
            
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                float progress = t / duration;
                transform.position = Vector3.Lerp(startPos, originalPosition, progress);
                yield return null;
            }
            
            transform.position = originalPosition;
        }
    }
}
