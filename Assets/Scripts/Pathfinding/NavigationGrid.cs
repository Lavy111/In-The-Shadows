using UnityEngine;
using System.Collections.Generic;

public class NavigationGrid : MonoBehaviour
{
    [SerializeField] private Vector2 gridSize = new Vector2(30, 30);
    [SerializeField] private float nodeRadius = 0.5f;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private bool showGrid = true;

    private GridNode[,] grid;
    private float nodeDiameter;
    private int gridSizeX;
    private int gridSizeZ;

    private void Awake()
    {
        nodeDiameter = nodeRadius * 2f;
        gridSizeX = Mathf.RoundToInt(gridSize.x / nodeDiameter);
        gridSizeZ = Mathf.RoundToInt(gridSize.y / nodeDiameter);

        CreateGrid();
    }
    public void CreateGrid()
    {
        grid = new GridNode[gridSizeX, gridSizeZ];
        Vector3 bottomLeft = transform.position
            - Vector3.right * gridSize.x / 2f
            - Vector3.forward * gridSize.y / 2f;
        for (int x = 0; x < gridSizeX; x++)
        {
            for (int z = 0; z < gridSizeZ; z++)
            {
                Vector3 worldPosition = bottomLeft
                    + Vector3.right * (x * nodeDiameter + nodeRadius)
                    + Vector3.forward * (z * nodeDiameter + nodeRadius);
                bool isWalkable = !Physics.CheckSphere(
                    worldPosition + Vector3.up,
                    nodeRadius + 0.1f,
                    obstacleMask);

                grid[x, z] = new GridNode(
                    isWalkable, worldPosition, x, z);
            }
        }
    }
    public GridNode GetNodeFromWorldPosition(Vector3 worldPosition)
    {
        Vector3 localPosition = worldPosition - transform.position;
        int x = Mathf.FloorToInt(
            (localPosition.x + gridSize.x / 2f) / nodeDiameter);

        int z = Mathf.FloorToInt(
            (localPosition.z + gridSize.y / 2f) / nodeDiameter);

        if (x < 0 || x >= gridSizeX || z < 0 || z >= gridSizeZ)
        {
            return null;
        }
        return grid[x, z];
    }
    public List<GridNode> GetNeighbours(GridNode node)
    {
        List<GridNode> neighbours = new List<GridNode>();
        Vector2Int[] directions =
        {
            new Vector2Int(0, 1),
            new Vector2Int(0, -1),
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0)
        };

        foreach (Vector2Int direction in directions)
        {
            int x = node.GridX + direction.x;
            int z = node.GridZ + direction.y;
            if (x >= 0 && x < gridSizeX && z >= 0 && z < gridSizeZ)
            {
                neighbours.Add(grid[x, z]);
            }
        }

        return neighbours;
    }
    public void ResetSearch() // This should reset node costs before performing another A* search.
    {
        foreach (GridNode node in grid)
        {
            node.GCost = int.MaxValue;
            node.HCost = 0;
            node.Parent = null;
        }
    }
    private void OnDrawGizmos()
    {
        if (grid == null || !showGrid)
        {
            return;
        }
        foreach (GridNode node in grid)
        {
            Gizmos.color = node.IsWalkable
                ? Color.green : Color.red;

            Gizmos.DrawCube(
                node.WorldPosition + Vector3.up * 0.05f,
                new Vector3(
                    nodeDiameter * 0.85f,
                    0.05f,
                    nodeDiameter * 0.85f));
        }
    }
}