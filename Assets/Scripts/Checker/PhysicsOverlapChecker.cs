using UnityEngine;

public class PhysicsOverlapChecker : MonoBehaviour, IOverlapChecker
{
    [Tooltip("Assign a dedicated 'Room' LayerMask to prevent the generator from detecting the player or items as an overlap.")]
    [SerializeField] private LayerMask roomLayerMask;

    public bool CheckOverlap(Block newBlock)
    {
        Physics.SyncTransforms();

        BoxCollider[] colliders = newBlock.GetComponentsInChildren<BoxCollider>();

        foreach (BoxCollider box in colliders)
        {
            Vector3 worldCenter = box.transform.TransformPoint(box.center);
            Vector3 worldExtents = box.size / 2f;
            
            worldExtents *= 0.95f; 

            Collider[] overlaps = Physics.OverlapBox(worldCenter, worldExtents, box.transform.rotation, roomLayerMask);

            foreach (Collider hit in overlaps)
            {
                if (!hit.transform.IsChildOf(newBlock.transform))
                {
                    return true;
                }
            }
        }

        return false;
    }
}