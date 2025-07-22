using UnityEngine;

namespace ShapeSorter
{
    public class SorterSlot : MonoBehaviour
    {
        [Header("Slot Settings")]
        [SerializeField] private ShapeType acceptedShapeType;
        [SerializeField] private Transform slotPosition;
        
        public ShapeType AcceptedShapeType => acceptedShapeType;
        
        public bool IsShapeInSlot(Vector3 shapePosition)
        {
            float distance = Vector3.Distance(shapePosition, slotPosition.position);
            float acceptDistance = 1.0f;
            return distance <= acceptDistance;
        }

        private void OnDrawGizmos()
        {
            if (slotPosition != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(slotPosition.position, 1.0f);
            }
        }
    }
}
