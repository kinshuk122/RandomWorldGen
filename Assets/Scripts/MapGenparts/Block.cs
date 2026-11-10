using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Block : MonoBehaviour
{
    public enum BlockCategory { Start, Connector, Intermediate, Objective, Exit, KeyRoom, SecondaryBranch }
    public BlockCategory blockCategory;

    public List<Socket> availableSockets = new List<Socket>();

    private void Awake()
    {
        availableSockets = GetComponentsInChildren<Socket>().ToList();
    }

    public List<Socket> GetOpenSockets()
    {
        return availableSockets.Where(s => !s.isConnected).ToList();
    }
}
