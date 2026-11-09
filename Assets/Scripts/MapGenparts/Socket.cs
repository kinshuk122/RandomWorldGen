using UnityEngine;

public class Socket : MonoBehaviour
{
    public SocketType socketType; 
    public bool isConnected = false;

    public void SealDoorway() 
    {
        if (!isConnected && socketType.sealedDoorPrefab != null)
        {
            Instantiate(socketType.sealedDoorPrefab, transform.position, transform.rotation, transform);
        }
    }
}