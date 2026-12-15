using UnityEngine;

public class GridNode
{
    public bool IsWalkable;
    public Vector3 WorldPosition;

    public int GridX;
    public int GridZ;
    public int GCost; // Movement cost from the starting node.
    public int HCost; // Estimated movement cost to the target node.
    public GridNode Parent; // Previous node used to reconstruct the final path.
    public int FCost // Total estimated cost of the path.
    {
        get { return GCost + HCost; }
    }
    public GridNode(bool isWalkable, Vector3 worldPosition,
        int gridX, int gridZ)
    {
        IsWalkable = isWalkable;
        WorldPosition = worldPosition;
        GridX = gridX;
        GridZ = gridZ;
    }
}