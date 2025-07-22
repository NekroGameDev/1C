using UnityEngine;

namespace ShapeSorter
{
    public class EffectBase : MonoBehaviour
    {
        [Header("Effect Settings")]
        [SerializeField] protected float lifeTime = 2f;
        [SerializeField] protected bool destroyOnStart = true;

        protected virtual void Start()
        {
            if (destroyOnStart)
            {
                Destroy(gameObject, lifeTime);
            }
        }

        public void DestroyEffect()
        {
            Destroy(gameObject);
        }

        public void SetLifeTime(float time)
        {
            lifeTime = time;
            if (destroyOnStart && gameObject != null)
            {
                CancelInvoke();
                Destroy(gameObject, lifeTime);
            }
        }
    }
}
