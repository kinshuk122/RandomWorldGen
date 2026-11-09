using UnityEngine;

using UnityEngine;

[CreateAssetMenu(fileName = "New Socket Type", menuName = "Procedural/Socket Type")]
public class SocketType : ScriptableObject
{
    public string typeName; 
    public Vector2Int dimensions;
    
    public GameObject sealedDoorPrefab; 
}
